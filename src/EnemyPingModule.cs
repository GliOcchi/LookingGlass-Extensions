using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using HarmonyLib;
using RoR2;
using RoR2.UI;
using UnityEngine;

namespace LookingGlassExtensions
{
    internal sealed class EnemyPingModule : IDisposable
    {
        private const string NemesisSpikestrip = "prodzpod.NemesisSpikestrip";
        private readonly Harmony harmony = new Harmony(Plugin.Guid + ".enemyping");
        private static readonly FieldInfo CurrentCard = AccessTools.Field(typeof(NotificationUIController), "currentNotification");
        private static readonly FieldInfo PendingCards = AccessTools.Field(typeof(CharacterMasterNotificationQueue), "notifications");
        private static readonly FieldInfo HudField = AccessTools.Field(typeof(NotificationUIController), "hud");
        private static readonly FieldInfo PrefabField = AccessTools.Field(typeof(NotificationUIController), "genericNotificationPrefab");
        private delegate void PushCard(CharacterMasterNotificationQueue queue, CharacterMasterNotificationQueue.NotificationInfo info, float duration);
        private static PushCard pushCard;
        private static bool warned;

        private sealed class Card
        {
            internal readonly Texture Portrait;
            internal Card(Texture portrait) => Portrait = portrait;
        }

        internal void Install()
        {
            var setup = AccessTools.Method(typeof(NotificationUIController), "SetUpNotification",
                new[] { typeof(CharacterMasterNotificationQueue.NotificationInfo) });
            var ping = AccessTools.Method(typeof(PingerController), "SetCurrentPing",
                new[] { typeof(PingerController.PingInfo) });
            var push = AccessTools.Method(typeof(CharacterMasterNotificationQueue), "PushNotification",
                new[] { typeof(CharacterMasterNotificationQueue.NotificationInfo), typeof(float) });
            if (setup == null || ping == null || push == null || CurrentCard == null || PendingCards == null)
                throw new MissingMethodException("Enemy ping notification API changed.");

            pushCard = (PushCard)Delegate.CreateDelegate(typeof(PushCard), push);
            harmony.Patch(setup, postfix: new HarmonyMethod(typeof(EnemyPingModule), nameof(ApplyPortrait)));
            harmony.Patch(ping, postfix: new HarmonyMethod(typeof(EnemyPingModule), nameof(OnPing)));
            if (HudField != null && PrefabField != null)
            {
                harmony.Patch(AccessTools.Method(typeof(NotificationUIController), nameof(NotificationUIController.Update)),
                    postfix: new HarmonyMethod(typeof(EnemyPingModule), nameof(UpdateAim)));
                harmony.Patch(AccessTools.Method(typeof(NotificationUIController), "OnDisable"),
                    postfix: new HarmonyMethod(typeof(EnemyPingModule), nameof(DisableAim)));
            }
        }

        private static void OnPing(PingerController __instance, PingerController.PingInfo __0)
        {
            if (!Plugin.Instance.EnemyPingEnabled.Value || !Run.instance || !__0.active || !__0.targetGameObject)
                return;

            try
            {
                var master = __instance.GetComponent<CharacterMaster>();
                if (!master || !master.hasAuthority || !master.playerCharacterMasterController ||
                    master.playerCharacterMasterController.networkUser?.localUser == null)
                    return;

                var target = __0.targetGameObject;
                var body = target.GetComponentInParent<CharacterBody>();
                if (!body || !body.healthComponent || !body.healthComponent.alive || !body.teamComponent ||
                    !TeamMask.GetEnemyTeams(master.teamIndex).HasTeam(body.teamComponent.teamIndex))
                    return;

                var queue = CharacterMasterNotificationQueue.GetNotificationQueueForMaster(master);
                if (!queue || PendingCards.GetValue(queue) is not IList pending || pending.Count > 1 ||
                    queue.GetCurrentNotification()?.data is Card)
                    return;

                var overrides = new CharacterMasterNotificationQueue.CustomOverrideInfo()
                    .SetTitleText(body.GetDisplayName())
                    .SetDescriptionText(Describe(body))
                    .SetIconColor(Color.white);
                var notification = new CharacterMasterNotificationQueue.NotificationInfo(
                    new Card(body.portraitIcon), null, overrides, false);
                pushCard(queue, notification, 4f);
            }
            catch (Exception ex)
            {
                ReportFailure(ex);
            }
        }

        private static void ApplyPortrait(NotificationUIController __instance, CharacterMasterNotificationQueue.NotificationInfo __0)
        {
            if (__0.data is not Card card)
                return;
            try
            {
                if (CurrentCard.GetValue(__instance) is GenericNotification notification && notification)
                    ConfigureCard(notification, card.Portrait);
            }
            catch (Exception ex)
            {
                ReportFailure(ex);
            }
        }

        internal static void ConfigureCard(GenericNotification notification, Texture portrait)
        {
            if (notification.asyncIconImage && portrait)
                notification.asyncIconImage.SetValue(portrait);
            notification.gameObject.AddComponent<EnemyCardPosition>();
        }

        private static void UpdateAim(NotificationUIController __instance)
        {
            if (!__instance.TryGetComponent<EnemyAimCard>(out var aim))
            {
                if (!Plugin.Instance.EnemyAimEnabled.Value || !Run.instance) return;
                aim = __instance.gameObject.AddComponent<EnemyAimCard>();
                aim.Hud = HudField.GetValue(__instance) as HUD;
                aim.Prefab = PrefabField.GetValue(__instance) as GameObject;
            }

            try
            {
                aim.Tick(CurrentCard.GetValue(__instance) as GenericNotification);
            }
            catch (Exception ex)
            {
                aim.Clear();
                ReportFailure(ex);
            }
        }

        private static void DisableAim(NotificationUIController __instance)
        {
            if (__instance.TryGetComponent<EnemyAimCard>(out var aim))
                aim.Clear();
        }

        private static void ReportFailure(Exception ex)
        {
            if (warned) return;
            warned = true;
            Plugin.Warn("Enemy ping card: " + ex);
        }

        internal static string Describe(CharacterBody body)
        {
            const int limit = 5;
            var lines = new List<string>(limit);
            var seen = new HashSet<string>(StringComparer.Ordinal);
            int count = 0;

            void Add(string line)
            {
                if (!seen.Add(line)) return;
                count++;
                if (lines.Count < limit) lines.Add(line);
            }

            foreach (var index in BuffCatalog.eliteBuffIndices)
            {
                var buff = BuffCatalog.GetBuffDef(index);
                if (!buff || !buff.eliteDef || !body.HasBuff(index)) continue;
                var elite = buff.eliteDef;
                string name = ReadToken(elite.modifierToken)?.Replace("{0}", "").Replace("{1}", "").Trim() ?? buff.name;
                string text = EliteText(elite, buff);
                if (text == null && unknownBuffs.Add(buff.name))
                    Plugin.LogInfo("Enemy ping: undocumented elite " + elite.modifierToken + " / " + buff.name + " on " + body.baseNameToken);
                Add(EnemyPingText.Format(name, text ?? "Effect details unavailable", affix: true));
            }

            foreach (var index in BuffCatalog.nonHiddenBuffIndices)
            {
                var buff = BuffCatalog.GetBuffDef(index);
                if (!buff || buff.eliteDef || !body.HasBuff(index)) continue;
                string name = ReadToken("LG_TOKEN_NAME_" + buff.name);
                string text = ReadToken("LG_TOKEN_DESCRIPTION_" + buff.name) ?? EnemyPingText.Buff(buff.name);
                if (name == null && text == null)
                {
                    if (!string.IsNullOrEmpty(buff.name) && unknownBuffs.Add(buff.name)) Plugin.LogInfo("Enemy ping: undocumented buff " + buff.name + " on " + body.baseNameToken);
                    continue;
                }
                int stacks = body.GetBuffCount(index);
                Add(EnemyPingText.Format((name ?? buff.name) + (stacks > 1 ? $" ×{stacks}" : ""), text));
            }

            var summary = new List<string>();
            string attacks = EnemyPingText.Monster(body.baseNameToken, Loaded("com.score.EnemiesPlusPlus", "1.2.2"));
            if (attacks != null)
                summary.Add(EnemyPingText.Format("Attacks", attacks));
            else if (body.skillLocator)
                foreach (var skill in body.skillLocator.AllSkills)
                {
                    if (!skill || !skill.skillDef) continue;
                    string text = ReadToken(skill.skillDef.skillDescriptionToken);
                    if (text == null) continue;
                    string entry = EnemyPingText.Format(ReadToken(skill.skillDef.skillNameToken) ?? "Attack", text);
                    if (!summary.Contains(entry)) summary.Add(entry);
                    if (summary.Count == limit) break;
                }

            if (summary.Count == 0)
            {
                if (unknownMonsters.Add(body.bodyIndex))
                    Plugin.LogInfo("Enemy card: undocumented monster " + body.baseNameToken + " / " + body.name);
            }

            if (summary.Count == 0)
                summary.Add(EnemyPingText.Format("Stats", $"HP {body.healthComponent.health:0}/{body.maxHealth:0} · Armor {body.armor:0.#}"));
            if (count > limit) lines.Add($"+{count - limit} more");
            return EnemyPingText.Compose(string.Join("\n", summary), string.Join("\n", lines));
        }

        private static readonly HashSet<BodyIndex> unknownMonsters = new HashSet<BodyIndex>();
        private static readonly HashSet<string> unknownBuffs = new HashSet<string>(StringComparer.Ordinal);

        private static string EliteText(EliteDef elite, BuffDef buff)
        {
            string token = elite.modifierToken;
            if (token == "ELITE_MODIFIER_PLATED" && Chainloader.PluginInfos.TryGetValue(NemesisSpikestrip, out var nemesis))
            {
                if (nemesis.Metadata.Version.ToString() != "1.2.0") return null;
                var config = ReworkConfig(nemesis, "NemesisSpikestrip.Main");
                if (config == null || !config.TryGetEntry<bool>("Plated", "Enabled", out var enabled)) return null;
                if (enabled.Value)
                    return config.TryGetEntry<int>("Plated", "Hits", out var hits) && hits.Value > 0
                        ? EnemyPingText.Plated(hits.Value)
                        : null;
            }

            string spikestripSection = token switch
            {
                "ELITE_MODIFIER_VEILED" => "Veiled",
                "ELITE_MODIFIER_WARPED" => "Warped",
                _ => null
            };
            if (spikestripSection != null && Chainloader.PluginInfos.TryGetValue(NemesisSpikestrip, out var spikestripRework))
            {
                if (spikestripRework.Metadata.Version.ToString() != "1.2.0") return null;
                var config = ReworkConfig(spikestripRework, "NemesisSpikestrip.Main");
                if (config != null && config.TryGetEntry<bool>(spikestripSection, "Enabled", out var enabled) && enabled.Value)
                {
                    if (spikestripSection == "Veiled" &&
                        config.TryGetEntry<bool>("Veiled", "Hit to Show Enemy", out var reveal) && reveal.Value)
                        return "Cloaks and moves faster. A hit reveals it temporarily.";
                    if (spikestripSection == "Warped" &&
                        config.TryGetEntry<float>("Warped", "Breakout Coefficient", out var breakout) && breakout.Value > 0)
                        return "Its hits make you levitate. Moving less horizontally helps the effect wear off faster.";
                }
            }

            bool tidesReworked = false;
            bool removeBarrier = false;
            string tidesSection = token switch
            {
                "ELITE_MODIFIER_RISINGTIDES_MONEY" => "Magnetic Elites",
                "ELITE_MODIFIER_RISINGTIDES_NIGHT" => "Nocturnal Elites",
                "ELITE_MODIFIER_RISINGTIDES_WATER" => "Aquamarine Elites",
                "ELITE_MODIFIER_RISINGTIDES_BARRIER" => "Bismuth Elites",
                _ => null
            };
            if (tidesSection != null && Chainloader.PluginInfos.TryGetValue("prodzpod.NemesisRisingTides", out var tides))
            {
                if (tides.Metadata.Version.ToString() != "1.0.9") return null;
                var config = ReworkConfig(tides, "NemesisRisingTides.Main");
                if (config == null || !config.TryGetEntry<bool>(tidesSection, "Enable Changes", out var changes))
                    return null;

                tidesReworked = changes.Value;
                if (tidesReworked && tidesSection == "Magnetic Elites" &&
                    config.TryGetEntry<bool>(tidesSection, "Money Sap Buff Enable", out var sap) && !sap.Value)
                    return "The gold-stealing aura is disabled.";
                if (tidesReworked && tidesSection == "Nocturnal Elites" &&
                    config.TryGetEntry<bool>(tidesSection, "Upgrade to T2", out var upgrade) && !upgrade.Value)
                    return "Darkens your vision on hit.";
                removeBarrier = tidesReworked && tidesSection == "Bismuth Elites" &&
                    config.TryGetEntry<bool>(tidesSection, "Remove Barrier Features", out var remove) && remove.Value;
            }
            string text = EnemyPingText.Elite(token, tidesReworked, removeBarrier);
            if (text != null) return text;

            return ReadToken("LG_TOKEN_DESCRIPTION_" + buff.name) ??
                ReadToken(elite.eliteEquipmentDef ? elite.eliteEquipmentDef.descriptionToken : null);
        }

        private static ConfigFile ReworkConfig(BepInEx.PluginInfo plugin, string mainType)
        {
            var type = plugin.Instance.GetType().Assembly.GetType(mainType);
            return type == null ? null : AccessTools.Field(type, "Config")?.GetValue(null) as ConfigFile;
        }

        private static bool Loaded(string guid, string version) =>
            Chainloader.PluginInfos.TryGetValue(guid, out var info) && info.Metadata.Version.ToString() == version;

        private static string ReadToken(string token)
        {
            if (string.IsNullOrEmpty(token) || Language.IsTokenInvalid(token)) return null;
            string value = Language.GetString(token).Trim();
            return EnemyPingText.IsDescription(value, token) ? value : null;
        }

        public void Dispose()
        {
            harmony.UnpatchSelf();
            foreach (var aim in UnityEngine.Object.FindObjectsOfType<EnemyAimCard>())
                UnityEngine.Object.Destroy(aim);
        }
    }
}
