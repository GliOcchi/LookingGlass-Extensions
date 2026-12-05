using System.Collections.Generic;

namespace LookingGlassExtensions
{
    internal readonly struct BuffText
    {
        internal readonly string Name, Description;
        internal BuffText(string name,string description){Name=name; Description=description;}
    }
    internal static class QualityBuffTexts
    {
        private static readonly Dictionary<string,BuffText> groups=new Dictionary<string,BuffText>
        {
            ["Slow60"]=new BuffText("Quality Slow","A slowing effect from Quality."),
            ["KillMoveSpeed"]=new BuffText("Hunter's Harpoon — Momentum","Accumulated movement-speed bonus from Quality Hunter's Harpoon. The bonus per buff depends on your quality copies. See the item tooltip for the current total."),
            ["AttackSpeedOnCrit"]=new BuffText("Predatory Instincts — Accumulated Speed","Accumulated attack-speed bonus from Quality Predatory Instincts. See the item tooltip for the current total."),
            ["WhipBoost"]=new BuffText("Red Whip — Quality Speed","Additional movement-speed effect from Quality Red Whip. Its strength depends on your quality copies."),
            ["Energized"]=new BuffText("War Horn — Quality Energized","Quality War Horn's attack-speed and skill-cooldown effects. Their strength depends on your quality copies."),
            ["KillEliteFrenzyBuff"]=new BuffText("Brainstalks — Accumulated Power","Accumulated damage bonus from Quality Brainstalks. See the item tooltip for the current total."),
            ["ArmorPlateBuildup"]=new BuffText("Repulsion Armor Plate — Buildup","Buildup toward Quality Repulsion Armor Plate's armor effect."),
            ["ArmorPlateBuff"]=new BuffText("Repulsion Armor Plate — Reactive Armor","Grants <style=cIsHealing>75 armor</style> while active."),
            ["BoostAllStatsBuff"]=new BuffText("Growth Nectar — Quality Effect","Enables Quality Growth Nectar's additional skill-cooldown reduction."),
            ["AttackSpeedPerNearbyAllyOrEnemyBuff"]=new BuffText("Quality Kill Boost — Speed and Range","Quality kill buffs increase attack speed and the nearby-unit detection diameter. See the item tooltip for current bonuses."),
            ["FragileDamageBonusBuff"]=new BuffText("Delicate Watch — Quality Power","Quality Delicate Watch's additional damage effect."),
            ["GoldArmorBuff"]=new BuffText("Roll of Pennies — Gold Armor","Armor effect from Quality Roll of Pennies, active while its money condition is met."),
            ["ToothPrimaryBuff"]=new BuffText("Monster Tooth — Primary Boost","Quality Monster Tooth's primary-skill effect."),
            ["ToothSecondaryBuff"]=new BuffText("Monster Tooth — Secondary Boost","Quality Monster Tooth's secondary-skill effect."),
            ["ShieldBoosterBuff"]=new BuffText("Kinetic Dampener — Stored Charge","Stored charge increases the next shield-break pulse's damage and radius. See the item tooltip for current charge and bonuses."),
            ["MultikillWarCryBuff"]=new BuffText("Berzerker's Pauldron — Accumulated Power","Accumulated quality damage bonus, applied while the native War Cry effect is active. See the item tooltip for the current active bonus."),
            ["TeamWarCry"]=new BuffText("Quality War Cry","Additional effects from Quality's team War Cry buff."),
            ["FullCrit"]=new BuffText("Ocular HUD — Quality Critical Effect","Critical-hit effect from Quality Ocular HUD."),
            ["LifeSteal"]=new BuffText("Quality Life Steal","Life-steal effect from Quality equipment."),
            ["BugBlock"]=new BuffText("Milky Chrysalis — Quality Swarm","Quality Milky Chrysalis's flight-related swarm effect."),
            ["Warbanner"]=new BuffText("Warbanner — Quality Speed","Additional attack speed from quality Warbanner buffs. The contribution follows each active buff's quality."),
            ["DelayedDamageDebuff"]=new BuffText("Warped Echo — Quality Effect","Debuff applied by Quality Warped Echo."),
            ["CrowbarCharge"]=new BuffText("Crowbar — Quality Charge","Tracks Quality Crowbar's charged-hit effect."),
            ["TeleportOnLowHealthOrbCharge"]=new BuffText("Unstable Transmitter — Orb Charge","Tracks orb charges from Quality Unstable Transmitter."),
            ["ArmorReductionOnHitCounter"]=new BuffText("Shattering Justice — Quality Buildup","Tracks Quality Shattering Justice's hit buildup."),
            ["BearVoidFog"]=new BuffText("Safer Spaces — Quality Fog","Fog effect created by Quality Safer Spaces."),
            ["KnurlReady"]=new BuffText("Colossal Knurl — Ready","Quality Colossal Knurl's proc is ready."),
            ["KnurlCooldown"]=new BuffText("Colossal Knurl — Cooldown","Quality Colossal Knurl's proc is recharging."),
            ["ParentEggOverheat"]=new BuffText("Planula — Overheat","Overheat effect from Quality Planula.")
        };
        private static readonly Dictionary<string,BuffText> singles=new Dictionary<string,BuffText>
        {
            ["BossStun"]=new BuffText("Quality Stun","Stun applied by a Quality effect."),
            ["SprintArmorWeaken"]=new BuffText("Rose Buckler — Weakening","Weakening effect from Quality Rose Buckler."),
            ["SprintArmorDashCooldown"]=new BuffText("Rose Buckler — Dash Cooldown","Quality Rose Buckler's dash effect is recharging."),
            ["HealCritBoost"]=new BuffText("Harvester's Scythe — Charged Swing","Healing has charged Quality Harvester's Scythe. A nearby primary hit can release the scythe swing."),
            ["MiniBossMarker"]=new BuffText("Quality Miniboss Marker","Marks a target for a Quality effect."),
            ["GoldenGun"]=new BuffText("Ghor's Tome — Golden Power","Each stack adds <style=cIsDamage>1% of character base damage</style> as bonus base damage."),
            ["PersonalShield"]=new BuffText("Personal Shield Generator — Stored Shield","Stored quality shield. Each stack adds <style=cIsHealing>1 shield</style>."),
            ["FeatherExtraJumps"]=new BuffText("Hopoo Feather — Extra Jumps","Extra jumps granted by Quality Hopoo Feather."),
            ["SlugHealth"]=new BuffText("Cautious Slug — Temporary Health","Temporary health from Quality Cautious Slug. This health is consumed by damage."),
            ["FruitTempHealth"]=new BuffText("Foreign Fruit — Temporary Health","Temporary health from Quality Foreign Fruit. This health is consumed by damage."),
            ["MiniBossCooldown"]=new BuffText("Quality Miniboss Effect — Cooldown","A Quality miniboss-related effect is recharging."),
            ["LifeStealSpeed"]=new BuffText("Life Steal — Movement Speed","Each stack adds <style=cIsUtility>1% movement speed</style>."),
            ["ScorpionVenom"]=new BuffText("Symbiotic Scorpion — Venom","Venom effect from Quality Symbiotic Scorpion."),
            ["Immobilized"]=new BuffText("Immobilized","Movement is restricted by a Quality effect."),
            ["ConstructBubble"]=new BuffText("Defense Nucleus — Shield","Shield effect from Quality Defense Nucleus."),
            ["ConstructBubbleCooldown"]=new BuffText("Defense Nucleus — Shield Cooldown","Quality Defense Nucleus's shield is recharging."),
            ["ShinyPearlLuck"]=new BuffText("Irradiant Pearl — Luck","Each stack adds <style=cIsUtility>0.01 luck</style>. See the item tooltip for the current quality luck bonus."),
            ["ChemicalBurn"]=new BuffText("Chemical Burn","Quality Power Elixir's chemical-burn effect."),
            ["DeathMarkSouls"]=new BuffText("Death Mark — Souls","Tracks souls for Quality Death Mark's soul-strike effect.")
        };
        internal static bool TryGroup(string id,int tier,out BuffText text)
        {
            if(groups.TryGetValue(id,out var entry) && tier>=1 && tier<=4)
            { text=new BuffText(entry.Name+" ("+QCounts.TierName(tier)+")",entry.Description);return true; }
            text=default;return false;
        }
        internal static bool TrySingle(string id,out BuffText text)=>singles.TryGetValue(id,out text);
    }
}
