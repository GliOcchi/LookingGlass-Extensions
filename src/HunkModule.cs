using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Linq.Expressions;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using MonoMod.RuntimeDetour;
using MonoMod.Cil;
using RoR2;
using RoR2.Skills;

namespace LookingGlassExtensions
{
    internal sealed class HunkModule : IDisposable
    {
        private readonly Dictionary<string, Entry> entries = new Dictionary<string, Entry>(StringComparer.Ordinal);
        private Assembly assembly;
        private Hook hook;
        private ILHook radialHook;
        [ThreadStatic] private static bool resolving;
        [ThreadStatic] private static bool radialDescription;
        private bool warned;
        private ConfigEntry<bool> glassStats;
        private IDictionary glassProcs;
        internal void Install()
        {
            assembly = Chainloader.PluginInfos[Plugin.Hunk].Instance.GetType().Assembly;
            Chainloader.PluginInfos[Plugin.Glass].Instance.Config.TryGetEntry<bool>(new ConfigDefinition("Misc", "Ability Proc Coefficients"), out glassStats);
            glassProcs = Chainloader.PluginInfos[Plugin.Glass].Instance.GetType().Assembly
                .GetType("LookingGlass.ItemStatsNameSpace.ProcCoefficientData")?.GetField("skills")?.GetValue(null) as IDictionary;
            var weapons = new Dictionary<string, object>();
            foreach (var weapon in (IEnumerable)assembly.GetType("HunkMod.HunkWeaponCatalog", true).GetField("weaponDefs").GetValue(null))
            {
                string key = Field<string>(weapon, "nameToken");
                if (!weapons.ContainsKey(key)) weapons.Add(key, weapon);
            }
            var body = BodyCatalog.FindBodyPrefab("RobHunkBody");
            if (!body) throw new InvalidOperationException("RobHunkBody unavailable");
            var locator = body.GetComponent<SkillLocator>();
            foreach (var slot in body.GetComponents<GenericSkill>())
            {
                if (!slot.skillFamily) continue; // Include knife skins, even when the base UI hides their slot.
                bool standard = slot == locator.primary || slot == locator.secondary || slot == locator.utility || slot == locator.special;
                foreach (var variant in slot.skillFamily.variants)
                {
                    if (!variant.skillDef) continue;
                    weapons.TryGetValue(variant.skillDef.skillNameToken ?? "", out var weapon);
                    if (variant.skillDef.skillNameToken == "ROB_HUNK_INFROCKET_NAME") weapons.TryGetValue("ROB_HUNK_WEAPON_ATM_NAME", out weapon);
                    Add(variant.skillDef, weapon, standard);
                }
            }
            foreach (var weapon in weapons.Values)
            {
                string id = WeaponId(Field<string>(weapon, "nameToken"));
                if (Profiles.TryGet(id, out _) || id == "ATM" || id == "ROCKETLAUNCHER" || id == "SCANNER" || id == "GRAPPLEGUN")
                {
                    Add(Field<SkillDef>(weapon, "primarySkillDef"), weapon, true);
                    AddWeaponItem(weapon);
                }
            }
            var readers = new Dictionary<object, WeaponReader>();
            foreach (var entry in entries.Values)
            {
                if (entry.Weapon == null) continue;
                if (!readers.TryGetValue(entry.Weapon, out var reader))
                    readers.Add(entry.Weapon, reader = CreateReader(entry.Weapon));
                entry.Reader = reader;
            }
            // The wheel's fixed-size center reads the same SkillDef token as loadout.
            // Scope only this read to stats without attachments; other tooltips stay complete.
            var radialUpdate = assembly.GetType("HunkMod.Modules.Components.WeaponRadial", true)
                .GetMethod("Update", BindingFlags.NonPublic | BindingFlags.Instance);
            radialHook = new ILHook(radialUpdate, il =>
            {
                var cursor = new ILCursor(il);
                if (!cursor.TryGotoNext(MoveType.After,
                    instruction => instruction.MatchLdfld<SkillDef>(nameof(SkillDef.skillDescriptionToken))) ||
                    !cursor.Next.MatchCall(typeof(Language), nameof(Language.GetString)))
                    throw new InvalidOperationException("HUNK radial description read changed; refusing a partial patch.");
                cursor.Remove();
                cursor.EmitDelegate<Func<string, string>>(RadialDescription);
            });
            // Hook the shared resolver, covering GetString, GetString(language), formatted strings and Skills/logbook UI.
            // Keep original tokens: TokenIsRegistered/IsTokenInvalid continue to work normally.
            hook = new Hook(typeof(Language).GetMethod(nameof(Language.GetLocalizedStringByToken), new[] { typeof(string) }),
                typeof(HunkModule).GetMethod(nameof(Resolve), BindingFlags.NonPublic | BindingFlags.Instance), this);
            Plugin.LogInfo("HUNK: " + entries.Count + " compact English descriptions; no SkillDef tokens or gameplay fields replaced.");
        }
        private static string RadialDescription(string token)
        {
            bool previous = radialDescription;
            radialDescription = true;
            try { return Language.GetString(token, "en"); }
            finally { radialDescription = previous; }
        }
        private void AddWeaponItem(object weapon)
        {
            // Weapon items have their own tokens, separate from the firing SkillDef.
            // Cover both LookingGlass's full description and the game's short pickup text.
            var item = Field<ItemDef>(weapon, "itemDef");
            if (!item) return;
            var entry = new Entry { Weapon = weapon, Standard = false };
            foreach (string token in new[] { item.descriptionToken, item.pickupToken })
                if (!string.IsNullOrEmpty(token)) entries[token] = entry;
        }
        private void Add(SkillDef skill, object weapon, bool standard)
        {
            if (!skill || string.IsNullOrEmpty(skill.skillDescriptionToken) || entries.ContainsKey(skill.skillDescriptionToken)) return;
            string name = skill.skillNameToken ?? "";
            string state = skill.activationState.stateType?.FullName ?? "";
            bool knife = name.StartsWith("ROB_HUNK_BODY_KNIFE_", StringComparison.Ordinal);
            bool tool = name == "ROB_HUNK_JETPACK_NAME" || name == "ROB_HUNK_SURVIVALKIT_NAME" || name == "Transceiver (Experimental)";
            if (weapon != null)
            {
                string id=WeaponId(Field<string>(weapon,"nameToken"));
                if (!Profiles.TryGet(id,out _) && id!="ATM" && id!="ROCKETLAUNCHER" && id!="SCANNER" && id!="GRAPPLEGUN") return;
            }
            if (weapon == null && !knife && !tool && !Profiles.HasAbility(state) && !state.EndsWith(".KickCombo") && !state.EndsWith(".Urostep")) return;
            entries.Add(skill.skillDescriptionToken, new Entry { Skill = skill, Weapon = weapon, State = state, Standard = standard, Knife = knife, Tool = tool });
        }
        private string Resolve(Func<Language, string, string> orig, Language language, string token)
        {
            if (resolving || token == null || !Plugin.Instance.HunkEnabled.Value) return orig(language, token);
            bool mangled = token == "ROB_HUNK_KEYWORD_MANGLED";
            bool keyword=token.StartsWith("ROB_HUNK_KEYWORD_",StringComparison.Ordinal);
            entries.TryGetValue(token, out var entry);
            if (!keyword && entry == null) return orig(language, token);
            resolving = true;
            try
            {
                if (mangled) return "<style=cKeywordName>Mangled</style><style=cSub>Stacks last 15s. At 6 stacks, deal <style=cIsDamage>2200% damage</style> and consume the stacks. Burst proc coefficient: <style=cIsDamage>0</style>.</style>";
                if (entry?.Reader != null)
                {
                    int variant = !radialDescription && Plugin.Instance.AttachmentNotes.Value ? 1 : 0;
                    if (!(entry.Standard && GlassStats() && GlassProc(entry.Skill.skillNameToken))) variant |= 2;
                    return entry.Reader.Get(variant);
                }
                var english = Language.FindLanguageByName("en") ?? language;
                if(keyword)
                {
                    if(token=="ROB_HUNK_KEYWORD_PERFECTPARRY") return "<style=cKeywordName>Perfect Parry</style><style=cSub>Stun the attacker, fully restore Utility charges and enable a <style=cIsDamage>Counterattack</style>. Parry hit: <style=cIsDamage>200% damage</style>.</style>";
                    return Display.CloseStyles(orig(english,token));
                }
                string original = orig(english, token);
                if (entry.Knife) return original;
                if (entry.Tool) return Tool(entry.Skill.skillNameToken, original);
                return Ability(entry, original);
            }
            catch (Exception ex)
            {
                if (!warned) { warned = true; Plugin.Warn("HUNK text fallback: " + ex); }
                return orig(language, token);
            }
            finally { resolving = false; }
        }
        private WeaponReader CreateReader(object weapon)
        {
            string id = WeaponId(Field<string>(weapon, "nameToken"));
            Profiles.TryGet(id, out var profile);
            Expression Static(string type, string name) => Expression.Field(null, assembly.GetType(type,true).GetField(name,BindingFlags.Public|BindingFlags.Static));
            Expression Instance(string name) => Expression.Field(Expression.Constant(weapon),name);
            Expression Number(float? fixedValue, string type, string field) => fixedValue.HasValue ? Expression.Constant(fixedValue.Value) : Static(type,field);
            Expression damage = Expression.Constant(0f), proc = Expression.Constant(1f), duration = Expression.Constant(0f), range = Expression.Constant(0f), dud = Expression.Constant(false);
            if (profile != null)
            {
                damage = Number(profile.FixedDamage,profile.State,profile.DamageField);
                proc = Number(profile.FixedProc,profile.State,profile.ProcField);
                duration = Number(profile.FixedDuration,profile.State,"baseDuration");
            }
            else if (id == "ATM")
            {
                damage = Static("HunkMod.SkillStates.Hunk.Weapon.ATM.Shoot","damageCoefficient");
                var config = assembly.GetType("HunkMod.Modules.Config",true).GetField("disableInfiniteRocketLauncher").GetValue(null);
                dud = Expression.Property(Expression.Constant(config,typeof(ConfigEntry<bool>)),nameof(ConfigEntry<bool>.Value));
            }
            else if (id == "ROCKETLAUNCHER") damage = Static("HunkMod.SkillStates.Hunk.Weapon.RocketLauncher.Shoot","damageCoefficient");
            else if (id == "GRAPPLEGUN") range = Static("HunkMod.SkillStates.Hunk.Weapon.GrappleGun.Shoot","range");
            var capture = WeaponSnapshot.CompileCapture(damage,proc,duration,Instance("reloadDuration"),range,
                Instance("magSize"),Instance("roundReload"),Instance("isInfinite"),dud);
            return new WeaponReader(capture, (snapshot,variant) => RenderWeapon(id,profile,snapshot,variant));
        }
        private static string RenderWeapon(string id, WeaponProfile p, WeaponSnapshot state, int variant)
        {
            if (id == "SCANNER") return "Locate the <style=cIsUtility>nearest unopened weapon case</style>.\n\n" + Display.Row("Search range", 5000, " m") + "No damage or ammunition cost.";
            if (id == "GRAPPLEGUN") return "Pull yourself toward terrain or enemies. <style=cIsUtility>Stuns enemies</style> on contact.\n\n" + Display.Row("Range", state.Range, " m") + "No direct damage or ammunition cost.";
            if (id == "ATM")
            {
                return "<style=cIsUtility>Infinite ammunition.</style> Explosive rocket launcher.\n\n" +
                    Display.Row("Damage per rocket", (state.Dud ? 1 : state.Damage) * 100, "%", "cIsDamage") +
                    Display.Row("Blast Proc Coefficient", 1, "", "cIsDamage") + Display.Row("Nominal rate", 60 / 1.4, " RPM × attack speed") +
                    Display.Row("Aim delay", 0.5, "s") + "Reload Time: <style=cIsUtility>Not required</style>." + (state.Dud ? "\n"+Display.Stack("Defective ATM-4 enabled in HUNK config.") : "");
            }
            if (id == "ROCKETLAUNCHER")
                return "Explosive anti-tank rocket.\n\n" + Display.Row("Damage per rocket", state.Damage * 100, "%", "cIsDamage") + Display.Row("Blast Proc Coefficient", 1, "", "cIsDamage") + Magazine(state) + Display.Row("Nominal rate", 100, " RPM × attack speed") + Display.Row("Aim delay", 0.5, "s");
            return WeaponPresentation.Render(state,id,p.Pellets,p.FixedCadence,variant);
        }
        private static string Magazine(WeaponSnapshot state)
        {
            int count = state.Magazine;
            bool rounds = state.RoundReload;
            string text = "Magazine: " + Display.Utility(count.ToString()) + "\n" + Display.Row(rounds?"Reload Time (empty)":"Reload Time",WeaponPresentation.EmptyReload(state.Reload,count,rounds),"s / attack speed");
            if (rounds) text += Display.Row("Insert interval",.4,"s / attack speed");
            if (state.Infinite) text += Display.Healing("Infinite reserve ammunition.") + "\n";
            return text;
        }
        private string Ability(Entry e, string original)
        {
            string state = e.State.Substring(e.State.LastIndexOf('.') + 1);
            string text;
            switch (state)
            {
                case "SwingKnife":
                    text = "<style=cIsUtility>Looting.</style> Slash nearby enemies for <style=cIsDamage>200% damage</style>, applying <style=cIsDamage>Mangled</style>.\n\n" +
                        "Mangled: <style=cIsDamage>6 stacks</style> trigger <style=cIsDamage>2200% damage</style> and consume all stacks. Stacks last <style=cIsUtility>15s</style>.\n" + Display.Row("Proc Coefficient", 1, "", "cIsDamage"); break;
                case "KickCombo": text = original + "\n\n" + Display.Row("Proc Coefficient", 1, " per melee hit", "cIsDamage"); break;
                case "Urostep":
                    text = original + "\n\n<style=cIsUtility>Perfect Dodge:</style> fully restores Utility charges and enables a counterattack.\n"; break;
                case "Step":
                    text = original + "\n\n" + "<style=cIsUtility>Perfect Dodge:</style> fully restores Utility charges and grants <style=cIsHealing>0.75s invulnerability</style>; enables a counterattack.\n"; break;
                case "TryParry":
                    text = "Block an attack and <style=cIsUtility>restore Utility charges</style>. A <style=cIsUtility>Perfect Parry</style> enables a counterattack.\n\n" + Display.Row("Parry hit", 200, "%", "cIsDamage") + Display.Row("Parry Proc Coefficient", 1, "", "cIsDamage"); break;
                case "Bash": text = "<style=cIsUtility>Stun</style> nearby enemies for <style=cIsDamage>400% damage</style>. A timed hit can trigger a <style=cIsUtility>Perfect Bash</style>.\n\n" + Display.Row("Radius", 5, " m") + Display.Row("Proc Coefficient", 1, "", "cIsDamage"); break;
                case "Mayhem": text = original + "\n\n" + "Requires a full <style=cIsUtility>Mayhem gauge</style>. Activation grants <style=cIsHealing>0.5s invulnerability</style>.\n"; break;
                default: text = original + "\n"; break;
            }
            if (!e.Standard || !GlassStats()) text += Display.Row("Skill Cooldown", e.Skill.baseRechargeInterval, "s");
            return text.TrimEnd();
        }
        private static string Tool(string name, string original)
        {
            if (name == "ROB_HUNK_SURVIVALKIT_NAME") return "Improve knife efficiency.\n\n" + "<style=cIsDamage>Mangled per hit:</style> <style=cIsUtility>2 stacks</style> instead of 1.\nMangled triggers <style=cIsDamage>2200% damage at 6 stacks</style>.";
            if (name == "ROB_HUNK_JETPACK_NAME") return "Press <style=cIsUtility>Jump while airborne</style> to boost in your movement direction.\n\n<style=cIsUtility>Mobility tool.</style> Deals no direct damage.";
            return original;
        }
        internal static T Field<T>(object obj, string field) => (T)obj.GetType().GetField(field).GetValue(obj);
        private static string WeaponId(string token) => token.StartsWith("ROB_HUNK_WEAPON_", StringComparison.Ordinal) && token.EndsWith("_NAME", StringComparison.Ordinal) ? token.Substring(16, token.Length - 21) : "";
        private bool GlassStats() => glassStats != null && glassStats.Value;
        private bool GlassProc(string name)
        {
            return name != null && glassProcs != null && glassProcs.Contains(name) && Convert.ToSingle(glassProcs[name]) >= 0;
        }
        public void Dispose() { hook?.Dispose(); radialHook?.Dispose(); entries.Clear(); }
        private sealed class Entry { internal SkillDef Skill; internal object Weapon; internal string State; internal bool Standard, Knife, Tool; internal WeaponReader Reader; }
        private sealed class WeaponReader
        {
            private readonly Func<WeaponSnapshot> capture;
            private readonly SnapshotTextCache<WeaponSnapshot> cache;
            internal WeaponReader(Func<WeaponSnapshot> capture, Func<WeaponSnapshot,int,string> render)
            { this.capture = capture; cache = new SnapshotTextCache<WeaponSnapshot>(render); }
            internal string Get(int variant) => cache.Get(capture(),variant);
        }
    }
}

