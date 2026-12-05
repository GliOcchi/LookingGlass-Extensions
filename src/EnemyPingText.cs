using System;
using System.Text.RegularExpressions;

namespace LookingGlassExtensions
{
    internal static class EnemyPingText
    {
        private static readonly Regex Highlights = new Regex(
            @"<[^>]+>|(?<![\p{L}\d])\d+(?:[.,]\d+)?(?:\s*%|[sm]\b)?|\b(?:attack speed|movement speed|damage over time|poison zones|poison|burns?|healing|armor|barrier|shields?|steal items|steal gold|invulnerable|knockback|freezing|slow(?:s)?|debuffs?)\b",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        internal static string Format(string label, string text, bool affix = false)
        {
            string heading = "<color=" + (affix ? "#FFBC90" : "#A8DEFF") + "><b>" + Highlight(label) + "</b></color>";
            return string.IsNullOrEmpty(text) ? heading : heading + (affix ? "\n" : "  ") + Highlight(text);
        }

        private static string Highlight(string text) => Highlights.Replace(text, match =>
            match.Value[0] == '<' ? match.Value :
            "<color=" + (char.IsDigit(match.Value[0]) ? "#FFD66B" : "#91DFD4") + ">" + match.Value + "</color>");

        internal static string Compose(string summary, string effects) =>
            string.IsNullOrEmpty(effects) ? summary : summary + "\n<color=#8196A5>────────────</color>\n" + effects;

        internal static bool IsDescription(string value, string token) =>
            !string.IsNullOrWhiteSpace(value) && value != token &&
            value.Trim('?', '.', ' ').Length != 0 &&
            !value.StartsWith("Become an aspect", StringComparison.OrdinalIgnoreCase);

        internal static string Plated(int hits) => hits == 1
            ? "Every hit can pass through plating. Its hits weaken your damage. Grants armor to nearby enemies on death."
            : $"Plating blocks all but every {hits} hits that can trigger on-hit effects. Its hits weaken your damage. Grants armor to nearby enemies on death.";

        internal static string Elite(string token, bool tidesReworked, bool removeBarrier = false) => token switch
        {
            "LITLEGACY_ELITE_MODIFIER_LEECHING" => "Heals by dealing damage and charges a healing pulse for allies. Hitting it during the charge weakens the pulse.",
            "LITLEGACY_ELITE_MODIFIER_FRENZYING" => "Moves and attacks faster, has shorter skill cooldowns, and periodically blinks toward its target.",
            "LITLEGACY_ELITE_MODIFIER_VOLATILE" => "Its hits explode. It can drop bombs as it loses health.",
            "ELITE_MODIFIER_COLLECTIVE" => "Links nearby enemies. Can sacrifice weakened linked allies to heal the group.",
            "ELITE_MODIFIER_DEATH" => "Raises nearby fallen allies as ghostly minions.",
            "ELITE_MODIFIER_FIRE" => "Burns on hit and leaves a trail of fire.",
            "ELITE_MODIFIER_LIGHTNING" => "Has shields and attaches delayed lightning bombs on hit.",
            "ELITE_MODIFIER_ICE" => "Slows on hit and leaves a freezing blast on death.",
            "ELITE_MODIFIER_POISON" => "Disables healing on hit and deploys spiked urchins.",
            "ELITE_MODIFIER_HAUNTED" => "Cloaks nearby allies and slows on hit.",
            "ELITE_MODIFIER_LUNAR" => "Uses shields in place of health and fires lunar projectiles.",
            "ELITE_MODIFIER_EARTH" => "Heals nearby allies and releases healing orbs on death.",
            "ELITE_MODIFIER_VOID" => "Applies Collapse on hit, periodically blocks a hit, and releases a Void Infestor on death.",
            "ELITE_MODIFIER_AURELIONITEAFFIX" => "Summons golden spikes from the ground and can knock gold out of targets on hit.",
            "ELITE_MODIFIER_BEADAFFIX" => "Links to nearby allies. Damaging linked enemies charges a crystal attack.",
            "ELITE_MODIFIER_PLATED" => "Plating reduces incoming damage. Its hits weaken your attacks.",
            "ELITE_MODIFIER_WARPED" => "Its hits make you levitate.",
            "ELITE_MODIFIER_VEILED" => "Spawns cloaked and faster. Cloaks again out of combat. Two hits break its cloak.",
            "ELITE_MODIFIER_ARAGONITE" => "Retaliates with explosions, buffs allies, and calls down lightning on death.",
            "SS2LOST_ELITE_MODIFIER_ECLIPSING" => "Pulses in combat to apply Eclipsed, which reduces healing and can block regeneration.",
            "SS2_ELITE_KINETIC" => "Periodically pulls nearby targets toward itself while in combat.",
            "SS2_ELITE_MODIFIER_SUPERFIRE" => "Periodically launches a large fireball.",
            "SS2_ELITE_MODIFIER_SUPERICE" => "Calls down ice meteors near targets.",
            "SS2_ELITE_MODIFIER_SUPERLIGHTNING" => "Sends lightning orbs to allies, boosting their movement and attack speed and reducing cooldowns.",
            "SS2_ELITE_MODIFIER_SUPEREARTH" => "Periodically sends ground projectiles out in several directions.",
            "SS2_ELITE_MODIFIER_PURPLE" => "Creates poison zones and applies poison damage over time.",
            "SS2_ELITE_MODIFIER_EMPYREAN" => "Combines several elite powers and gains levels.",
            "ELITE_MODIFIER_RISINGTIDES_MIRROR" => "Spawns decoy clones and can steal items on hit.",
            "SS2_ELITE_MODIFIER_ULTRA" => "Boosts its own movement speed and damage and strengthens nearby allies.",
            "SS2_ELITE_MODIFIER_ETHEREAL" => "Raises enemy levels.",
            "ELITE_MODIFIER_SCRAP" => "Uses a randomly assigned equipment and tries to keep its distance.",
            "ELITE_MODIFIER_NEMESISRISINGTIDES_OPPRESSIVE" => "Increases gravity nearby and briefly disables jumping on hit.",
            "ELITE_MODIFIER_NEMESISRISINGTIDES_BUFFERED" => "Gains barrier on hit. Barrier reduces damage and prevents knockback. Grants barrier to nearby enemies on death.",
            "ELITE_MODIFIER_RISINGTIDES_MONEY" => tidesReworked
                ? "Enemies in its zone steal gold when they hit you."
                : "Drains nearby players' gold and forces airborne targets down on hit.",
            "ELITE_MODIFIER_RISINGTIDES_NIGHT" => tidesReworked
                ? "Blinds on hit and boosts nearby enemies' attack and movement speed."
                : "Blinds on hit and closes in quickly if left unharmed.",
            "ELITE_MODIFIER_RISINGTIDES_WATER" when tidesReworked => "Its zone blocks periodic hits against protected enemies. Fires bubbles.",
            "ELITE_MODIFIER_RISINGTIDES_WATER" => "Invulnerable while idle. Traps targets in bubbles on hit.",
            "ELITE_MODIFIER_RISINGTIDES_BARRIER" => removeBarrier
                ? "Applies random debuffs on hit."
                : "Applies random debuffs on hit. Its barrier does not decay and prevents knockback.",
            "ELITE_MODIFIER_RISINGTIDES_BLACKHOLE" => "Marks targets on hit. Marks pull targets in and detonate when stacked.",
            "ELITE_MODIFIER_RISINGTIDES_IMPPLANE" => "Creates a fissure that fires projectiles. Its hits apply a damaging scar.",
            _ => null
        };

        internal static string Buff(string name) => name switch
        {
            "BuffSuperLightningOrb" => "Increases movement and attack speed and reduces skill cooldowns.",
            "BuffAffixStorm" => "Stormborn. Increased health, movement speed and attack speed.",
            "bdPurplePoison" => "Takes poison damage over time.",
            "bdArmorBoost" => "Increases armor.",
            "bdWarCryBuff" or "bdTeamWarCry" => "Increases attack and movement speed.",
            "bdCloak" => "Makes the target invisible.",
            "bdHiddenInvincibility" or "bdImmune" => "Prevents incoming damage.",
            "bdHealingDisabled" => "Prevents healing.",
            _ => null
        };

        internal static string Monster(string token, bool enemiesPlus) => token switch
        {
            "BEETLE_BODY_NAME" => enemiesPlus ? "Spits BeetleJuice, burrows to close gaps, and headbutts up close." : "Closes in and headbutts at melee range.",
            "BEETLEGUARD_BODY_NAME" when enemiesPlus => "Can raise its own armor and boost nearby allies' attack and movement speed.",
            "BEETLEGUARD_BODY_NAME" => "Slams the ground and sends a shockwave forward.",
            "BISON_BODY_NAME" => "Charges toward targets and headbutts up close.",
            "TITAN_BODY_NAME" => "Charges a sustained laser and summons a fist from the ground.",
            "VULTURE_BODY_NAME" => "Fires wind blades from range.",
            "PARENT_BODY_NAME" => "Closes the distance and slams the ground.",
            "GRANDPARENT_BODY_NAME" => "Swipes and throws projectiles. Can summon a burning sun.",
            "GRAVEKEEPER_BODY_NAME" => "Fires a projectile barrage and uses a hook attack.",
            "ROBOBALLMINI_BODY_NAME" => "Fires an eye beam.",
            "ROBOBALLBOSS_BODY_NAME" => "Fires charged eye attacks and deploys Solus Probes.",
            "MINORCONSTRUCT_BODY_NAME" => "Opens its shell to charge and fire a beam.",
            "VOIDJAILER_BODY_NAME" => "Fires projectiles and can capture a target.",
            "VOIDBARNACLE_BODY_NAME" => "Attaches to a surface and charges ranged shots.",
            "HERMIT_CRAB_BODY_NAME" => "Burrows and fires mortar shells from long range.",
            "TITANGOLD_BODY_NAME" => "Fires a sustained golden laser and summons a fist from the ground.",
            "IMPBOSS_BODY_NAME" => "Teleports, slashes up close, and throws volleys of spikes.",
            "VOIDRAIDCRAB_BODY_NAME" => "Fires missiles and sweeping beams, and can pull targets toward it.",
            "CLAYGRENADIER_BODY_NAME" => "Throws barrels and slams its head into nearby targets.",
            "SCORCHLING_BODY_NAME" => "Burrows, breaches the surface, and launches lava bombs.",
            "CHILD_BODY_NAME" => "Charges and fires an energy ball.",
            "HALCYONITE_BODY_NAME" => "Swipes at close range and fires a triple laser.",
            "SCAVLUNAR1_BODY_NAME" or "SCAVLUNAR2_BODY_NAME" or "SCAVLUNAR3_BODY_NAME" or "SCAVLUNAR4_BODY_NAME"
                => "Uses Scavenger attacks and carries a distinct set of items.",
            "WORKERUNIT_BODY_NAME" => "Winds up and lunges with its drill.",
            "TANKER_BODY_NAME" => "Spreads accelerant and sets it on fire.",
            "IRONHAULER_BODY_NAME" => "Fires projectiles at range.",
            "EXTRACTORUNIT_BODY_NAME" => "Lunges at nearby targets.",
            "SOLUSAMALGAMATOR_BODY_NAME" => "Uses artillery, beams, and flamethrowers. Can detach its components.",
            "SOLUSHEART_BODY_NAME" => "Teleports and attacks with ground slams, grid patterns, and orbital strikes.",
            "SOLUSWING_BODY_NAME" => "Uses laser bursts, a laser grid, and gravity pulses.",
            "LYNXARCHER_BODY_NAME" => "Fires arrows, including volleys of multiple arrows.",
            "LYNXAMBUSHER_BODY_NAME" => "Winds up and hurls a projectile.",
            "LYNX2_BODY_NAME" => "Uses consecutive swipes and a heavy ground slam.",
            "ACOLYTE_BODY_NAME" => "Throws javelins.",
            "PROVIDENCE_BODY_NAME" => "Uses teleporting sword attacks, mine rings, and laser-firing clones.",
            "PROVIDENCE_SHADOW_BODY_NAME" => "Uses sword swipes, slams, and tracking or sweeping lasers.",
            "LITLEGACY_MECHSPIDERLING_NAME" => "Charges and fires taser bolts.",
            "FLYINGVERMIN_BODY_NAME" => "Flies and spits a projectile at distant targets.",
            "VERMIN_BODY_NAME" => "Chases targets and lashes them with its tongue.",
            "GREATERWISP_BODY_NAME" => "Charges and fires its cannons.",
            "GUP_BODY_NAME" => "Erupts with spikes and splits into Geeps when killed.",
            "GEEP_BODY_NAME" => "Erupts with spikes and splits into Gips when killed.",
            "GIP_BODY_NAME" => "Erupts with spikes at close range.",
            "ACIDLARVA_BODY_NAME" => "Leaps at targets.",
            "NULLIFIER_BODY_NAME" => "Aims and fires void portal bombs.",
            "VOIDMEGACRAB_BODY_NAME" => "Fires charged cannon shots and void missiles.",
            "MEGACONSTRUCT_BODY_NAME" => "Raises a shield and summons Alpha Constructs.",
            "SCAV_BODY_NAME" => "Fires an energy cannon, throws sacks, and can acquire items.",
            "GOLEM_BODY_NAME" => "Charges a targeted laser shot.",
            "WISP_BODY_NAME" => enemiesPlus ? "Charges and fires a burst of projectiles." : "Fires ranged shots after a short charge.",
            "LEMURIAN_BODY_NAME" when enemiesPlus => "Lunges into its bite and spits fireballs at range.",
            "LEMURIAN_BODY_NAME" => "Bites at close range and spits fireballs at range.",
            "LEMURIANBRUISER_BODY_NAME" => "Uses a close-range flame breath and a volley of fireballs.",
            "JELLYFISH_BODY_NAME" => "Floats toward targets and explodes at close range.",
            "BELL_BODY_NAME" => enemiesPlus
                ? "Throws heavy spiked projectiles and can grant armor to a nearby ally."
                : "Summons and throws heavy spiked projectiles.",
            "BEETLEQUEEN_BODY_NAME" when enemiesPlus => "Spits acid and summons wards. Both can apply stacking BeetleJuice.",
            "BEETLEQUEEN_BODY_NAME" => "Spits acid and summons wards.",
            "IMP_BODY_NAME" when enemiesPlus => "Throws void spikes at range and slashes up close.",
            "RISINGTIDES_MUSHSUPPORTER_BODY_NAME" => "Releases spores that damage players and heal monsters. Burrows to pursue distant targets.",
            "LUNARGOLEM_BODY_NAME" when enemiesPlus => "Can raise its armor and apply Helfire while its shell is active.",
            "LUNARWISP_BODY_NAME" when enemiesPlus => "Fires a sustained barrage and launches an orb that applies stacking Helfire, which burns and suppresses healing.",
            "CLAYBRUISER_BODY_NAME" => "Winds up a sustained barrage of shots.",
            "MINIMUSHROOM_BODY_NAME" => "Lobs a projectile that leaves a damaging zone.",
            "CLAYBOSS_BODY_NAME" => "Throws tar and can pull nearby targets in to drain health.",
            "VAGRANT_BODY_NAME" => "Launches energy projectiles and charges a large blast at low health.",
            "IMP_BODY_NAME" => "Teleports and slashes at close range.",
            "LUNARGOLEM_BODY_NAME" => "Charges twin shots and can retreat into its shell.",
            "LUNARWISP_BODY_NAME" => "Fires sustained gunfire and launches a seeking bomb.",
            "LUNAREXPLODER_BODY_NAME" => "Fires lunar shards.",
            "MAGMAWORM_BODY_NAME" or "ELECTRICWORM_BODY_NAME" when enemiesPlus
                => "Burrows, tracks targets through turns, and leaps into the air.",
            "MAGMAWORM_BODY_NAME" or "ELECTRICWORM_BODY_NAME" => "Burrows and breaches the ground while pursuing targets.",
            "BROTHER_BODY_NAME" => "Uses hammer slams, lunar shard volleys, and a leaping area attack.",
            "KARMASPIRE_BODY_NAME" => "Fires projectiles and places crystals.",
            "FALSESONBOSS_BODY_NAME" => "Swings a club, slams fissures into the ground, and uses Lunar Gaze.",
            "VOIDINFESTOR_BODY_NAME" => "Leaps onto an eligible target and infests it.",
            "DEFECTIVEUNIT_BODY_NAME" => "Uses a denial projectile and can detonate.",
            "MINEPOD_BODY_NAME" => "Teleports and plants mines.",
            "WORKERUNIT_MINE_BODY_NAME" => "Arms itself and detonates.",
            "SOLUSAMALGAMATOR_FLAMETHROWERCANNON_BODY_NAME" => "A detached flamethrower component of the Solus Amalgamator.",
            "SOLUSAMALGAMATOR_MISSILEPOD_BODY_NAME" => "A detached missile pod of the Solus Amalgamator.",
            "SOLUSAMALGAMATOR_THRUSTER_BODY_NAME" => "A detached thruster of the Solus Amalgamator.",
            "VULTUREHUNTER_BODY_NAME" => "Makes bombing runs, throws a spear, and fires a Solus laser.",
            "BIGMUSH_BODY_NAME" => "Creates a mycelium cage and uses spore-based abilities.",
            "MINILYNX_BODY_NAME" => "Nips at nearby targets.",
            "MIMIC_BODY_NAME" => "Disguises itself as a chest. Uses its tongue and can swallow a target.",
            "REAPER_BODY_NAME" => "Uses slashing projectiles, chain attacks, and a soul storm.",
            "CHARACTER_SIGMACONSTRUCT_NAME" => "Opens up to fire a sweeping beam.",
            "SS2_MIMIC_BODY_NAME" => "Disguises itself as a security chest before revealing itself.",
            "SS2_LAMPBOSS_BODY_NAME" => "Fires orbs and summons lamps.",
            "FROSTWISP_BODY_NAME" => "Charges and creates a frost blast on the ground near its target.",
            "SANCTUMWISP_BODY_NAME" => "Fires cannon shots and channels a ward on nearby allies. Hits on warded enemies trigger on-hit effects at 25% of their normal proc coefficient.",
            "COILGOLEM_BODY_NAME" => "Burrows through the ground and emerges as a long stone construct.",
            "BRASSMONOLITH_BODY_NAME" => "Fires volleys and charged projectiles, and uses shockwaves.",
            "SS2_RUNSHROOM_BODY_NAME" => "Releases damaging spores near itself.",
            "SS2_CLAYMONGER_BODY_NAME" => "Winds up and charges at targets.",
            "SS2_ACIDBUG_BODY_NAME" => "Dashes and fires acid.",
            "SS2_AGARTHAN_BODY_NAME" => "Bites at close range and spits at distant targets.",
            "POTMOBILEMONSTER_BODY_NAME" => "Leaves a damaging tar trail.",
            "SS2_MIMIC_EQUIP_BODY_NAME" => "Disguises itself as an equipment barrel and steals equipment.",
            _ => null
        };
    }
}
