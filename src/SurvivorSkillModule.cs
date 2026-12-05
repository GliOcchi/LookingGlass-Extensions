using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using MonoMod.RuntimeDetour;
using RoR2;
using RoR2.Skills;

namespace LookingGlassExtensions
{
    internal sealed class SurvivorSkillModule : IDisposable
    {
        internal const string Honey = "com.YourName.honey";
        internal const string Elementalist = "com.Nebulos.Elementalist";
        internal const string Zero = "com.tox.zero";
        private readonly Dictionary<string, Entry> descriptions = new Dictionary<string, Entry>(StringComparer.Ordinal);
        private readonly Dictionary<string, string> names = new Dictionary<string, string>(StringComparer.Ordinal);
        private readonly HashSet<string> warned = new HashSet<string>();
        private readonly Dictionary<string, float> registeredProcs = new Dictionary<string, float>();
        private Hook hook;
        private ConfigEntry<bool> glassStats;
        private IDictionary glassProcs;
        [ThreadStatic] private static bool resolving;

        private sealed class Entry
        {
            internal string Hero, Id;
            internal SkillDef Skill;
            internal bool Standard;
            internal Func<string, double> Read;
        }

        internal void Install()
        {
            var glass = Chainloader.PluginInfos[Plugin.Glass].Instance;
            glass.Config.TryGetEntry(new ConfigDefinition("Misc", "Ability Proc Coefficients"), out glassStats);
            glassProcs = glass.GetType().Assembly.GetType("LookingGlass.ItemStatsNameSpace.ProcCoefficientData")
                ?.GetField("skills")?.GetValue(null) as IDictionary;
            AddHero(Honey, "0.3.0", "YOURNAME_HONEY_", "HoneyMod.HoneyPlugin");
            AddHero(Elementalist, "0.1.3", "NEBULOS_ELEMENTALIST_", "ElementalistMod.ElementalistPlugin");
            AddHero(Zero, "1.0.2", "ZERO_", "ZeroHunter.Plugin");
            if (descriptions.Count == 0) return;
            hook = new Hook(typeof(Language).GetMethod(nameof(Language.GetLocalizedStringByToken), new[] { typeof(string) }),
                typeof(SurvivorSkillModule).GetMethod(nameof(Resolve), BindingFlags.NonPublic | BindingFlags.Instance), this);
            Plugin.LogInfo("Survivor skill descriptions: " + descriptions.Count + " skill/passive tokens mapped.");
        }

        private void AddHero(string guid, string version, string prefix, string rootType)
        {
            if (!Plugin.Supported(guid, version)) return;
            try
            {
                var assembly = Chainloader.PluginInfos[guid].Instance.GetType().Assembly;
                var reader = new LiveObjectNumbers(assembly.GetType(rootType, true));
                foreach (var skill in SkillCatalog.allSkillDefs)
                {
                    if (!skill || skill.skillNameToken == null || !skill.skillNameToken.StartsWith(prefix, StringComparison.Ordinal)) continue;
                    string id = skill.skillNameToken.Substring(prefix.Length);
                    if (!id.EndsWith("_NAME", StringComparison.Ordinal)) continue;
                    id = id.Substring(0, id.Length - 5);
                    string probe = Render(guid, id, reader.Read, true);
                    if (probe == null) continue;
                    var proc = SingleProc(guid, id, reader.Read);
                    if (proc.HasValue && glassProcs != null && !glassProcs.Contains(skill.skillNameToken))
                    {
                        glassProcs.Add(skill.skillNameToken, proc.Value);
                        registeredProcs.Add(skill.skillNameToken, proc.Value);
                    }
                    descriptions[skill.skillDescriptionToken] = new Entry
                    {
                        Hero = guid, Id = id, Skill = skill, Read = reader.Read,
                        Standard = true
                    };
                    if (guid == Zero && SurvivorSkillRules.ZeroNames.TryGetValue(id, out var english))
                        names[skill.skillNameToken] = english;
                }
                if (guid == Zero)
                {
                    descriptions["ZERO_PASSIVE_DESC"] = new Entry { Hero = guid, Id = "PASSIVE", Read = reader.Read };
                    names["ZERO_PASSIVE_NAME"] = "Boldness";
                    names["ZERO_SUBTITLE"] = "The Shrouded Hunter";
                    names["ZERO_DESCRIPTION"] = "Ziro fights with freely aimed crossbow bolts. Direct primary hits build Boldness, increasing damage dealt and taken. Use movement skills to reposition and line up Shadow Recall paths. Flame Grave consumes bolt shadows to burn marked enemies.";
                }
                if (guid == Elementalist)
                    descriptions["NEBULOS_ELEMENTALIST_PASSIVE_DESCRIPTION"] =
                        new Entry { Hero = guid, Id = "PASSIVE", Read = reader.Read };
            }
            catch (Exception error)
            {
                Plugin.Warn("Survivor descriptions unavailable for " + guid + ": " + error);
            }
        }

        private static float? SingleProc(string hero, string id, Func<string, double> read)
        {
            if (hero == Honey)
                return id is "CHESTBEAT" or "PASSIVE_ENERGY" or "PASSIVE_FUR" ? -1f : 1f;
            if (hero == Zero)
            {
                switch (id)
                {
                    case "SECONDARY": return 0.7f;
                    case "BOLT": return 0.4f;
                    case "SPECIAL": return 0.5f;
                    case "SALVE": return null; // The two firing modes have different coefficients.
                    case "UTILITY": case "HOOK": case "GLIDE": case "APEX": case "PASSIVE": return -1f;
                    default: return 1f;
                }
            }
            const string prefix = "ElementalistMod.Survivors.Elementalist.Elements.Fire.";
            switch (id)
            {
                case "FIRE_AXE_BLISTERING_CLEAVE":
                    return (float)read(prefix + "Axe.FireAxeSkills::blisteringCleaveProc");
                case "FIRE_AXE_BLAZING_GUILLOTINE":
                    return (float)read(prefix + "Axe.FireAxeSkills::blazingGuillotineProc");
                case "FIRE_SWORD_THERMAL_VENT":
                    return (float)read(prefix + "Sword.FireSwordSkills::thermalVentProc");
                case "FIRE_SWORD_COMBUSTING_DASH":
                    return (float)read(prefix + "Sword.FireSwordSkills::combustingDashProc");
                case "FIRE_CROSSBOW_SIZZLING_VOLLEY":
                    return (float)read(prefix + "Crossbow.FireCrossbowSkills::sizzlingVolleyProc");
                case "FIRE_SWORD_FIERY_FLOURISH": case "SPECIAL_BOMB": return null;
                case "FIRE_SWORD_SOLAR_FLARE": case "FIRE_AXE_SUPERHEATED_EXECUTIONER":
                case "FIRE_CROSSBOW_OVERHEATED_SYSTEMS": case "PASSIVE": return -1f;
                default: return 1f;
            }
        }

        private static string Render(string hero, string id, Func<string, double> read, bool showProc)
        {
            if (hero == Honey) return SurvivorSkillRules.Honey(id, read, showProc);
            if (hero == Zero) return SurvivorSkillRules.Zero(id, read, showProc);
            if (id == "PASSIVE")
                return "Critical hits apply Elementalist Burn. Hits on burning enemies refresh its decay timer.\n\n" +
                    Display.Row("Burn damage per stack", 50, "% base damage / s", "cIsDamage") +
                    Display.Row("Stack decay interval", 2, "s") + Display.Row("Burn proc", 0);
            return ElementalistSkillRules.Extras(id, read, showProc);
        }

        private string Resolve(Func<Language, string, string> orig, Language language, string token)
        {
            if (resolving || token == null || !Plugin.Instance.SurvivorDetails.Value) return orig(language, token);
            if (names.TryGetValue(token, out var name)) return name;
            if (!descriptions.TryGetValue(token, out var entry)) return orig(language, token);
            resolving = true;
            try
            {
                bool nativeStats = entry.Standard && glassStats != null && glassStats.Value;
                bool nativeProc = nativeStats && entry.Skill && glassProcs != null &&
                    glassProcs.Contains(entry.Skill.skillNameToken) && Convert.ToSingle(glassProcs[entry.Skill.skillNameToken]) >= 0;
                string rows = Render(entry.Hero, entry.Id, entry.Read, !nativeProc);
                string text;
                if (entry.Hero == Elementalist && entry.Id != "PASSIVE")
                {
                    var english = Language.FindLanguageByName("en") ?? language;
                    text = Display.Append(Display.CloseStyles(orig(english, token)), rows.TrimEnd());
                }
                else text = rows;
                if (entry.Skill && entry.Skill.baseMaxStock > 1)
                    text += "\n" + Display.Row("Charges", entry.Skill.baseMaxStock);
                if (entry.Skill && !nativeStats)
                    text += "\n" + Display.Row("Skill Cooldown", entry.Skill.baseRechargeInterval, "s");
                if (entry.Skill && entry.Skill.beginSkillCooldownOnSkillEnd)
                    text += "\n" + Display.Stack("Recharge begins after the skill ends.");
                return text.TrimEnd();
            }
            catch (Exception error)
            {
                if (warned.Add(token)) Plugin.Warn("Survivor skill description fallback for " + token + ": " + error);
                return orig(language, token);
            }
            finally { resolving = false; }
        }

        public void Dispose()
        {
            hook?.Dispose();
            if (glassProcs == null) return;
            foreach (var pair in registeredProcs)
                if (glassProcs.Contains(pair.Key) && Convert.ToSingle(glassProcs[pair.Key]) == pair.Value)
                    glassProcs.Remove(pair.Key);
            registeredProcs.Clear();
        }
    }
}
