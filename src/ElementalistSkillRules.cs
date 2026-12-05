using System;
namespace LookingGlassExtensions
{
    internal static class ElementalistSkillRules
    {
        internal static string Extras(string id, Func<string, double> read, bool showProc)
        {
            const string prefix = "ElementalistMod.Survivors.Elementalist.Elements.Fire.";
            double Sword(string field) => read(prefix + "Sword.FireSwordSkills::" + field);
            double Axe(string field) => read(prefix + "Axe.FireAxeSkills::" + field);
            double Crossbow(string field) => read(prefix + "Crossbow.FireCrossbowSkills::" + field);
            string Row(string label, double value, string units = "") => Display.Row(label, value, units);
            string Proc(double value) => showProc ? Row("Proc Coefficient", value) : "";
            switch (id)
            {
                case "FIRE_SWORD_BURNING_BLADE": return Proc(1);
                case "FIRE_SWORD_FIERY_FLOURISH":
                    return "Combo proc coefficients: <style=cIsDamage>1 / 1 / 1.3</style>.\n";
                case "FIRE_SWORD_BLAZING_BLAST":
                    return Proc(1) + Row("Finisher wave proc", Sword("blazingBlastProjectileProc"));
                case "FIRE_SWORD_SEARING_UPPERCUT": return Proc(1);
                case "FIRE_SWORD_IGNITED_INSCRIPTION":
                    return Proc(1) + Row("Slam radius", Sword("ignitedInscriptionRadius"), " m");
                case "FIRE_SWORD_THERMAL_VENT": return Proc(Sword("thermalVentProc"));
                case "FIRE_SWORD_EMBER_TRAIL":
                    return Proc(1) + Row("Trail radius", Sword("emberTrailGroundRadius"), " m");
                case "FIRE_SWORD_COMBUSTING_DASH": return Proc(Sword("combustingDashProc"));
                case "FIRE_SWORD_SOLAR_FLARE":
                    return "Primary empowerment begins after the transformation ends.\n";
                case "FIRE_AXE_IGNITING_CHOP":
                    return Proc(1) + Row("Burn stacks counted", Axe("ignitingChopMaxBonusStacks"));
                case "FIRE_AXE_BLISTERING_CLEAVE":
                    return Proc(Axe("blisteringCleaveProc")) +
                        Row("Maximum damage within", Axe("blisteringCleaveNearDistance"), " m") +
                        Row("Minimum damage from", Axe("blisteringCleaveFarDistance"), " m");
                case "FIRE_AXE_FLARING_REND": return Proc(1);
                case "FIRE_AXE_BLAZING_GUILLOTINE": return Proc(Axe("blazingGuillotineProc"));
                case "FIRE_AXE_DEFLAGRATING_STRIKE": return Proc(1);
                case "FIRE_AXE_MAGMA_CLEFT": return Proc(1);
                case "FIRE_AXE_FIERY_CHARGE":
                    return Proc(1) + Row("Maximum charge time", Axe("fieryChargeDuration"), "s");
                case "FIRE_AXE_INCINERATING_VAULT": return Proc(1);
                case "FIRE_AXE_SUPERHEATED_EXECUTIONER":
                    return Row("Damage multiplier below threshold", Axe("executionerDamageMultiplier"), "×");
                case "FIRE_CROSSBOW_BLISTERING_BOLTS":
                    return Proc(1) + Row("Nominal shot interval", Crossbow("blisteringBoltsDuration"), "s / attack speed");
                case "FIRE_CROSSBOW_FLARING_BOLT":
                    return Proc(1) + Row("Base full-charge time", Crossbow("flaringBoltChargeDuration"), "s");
                case "FIRE_CROSSBOW_VOLATILE_BOLT":
                    return Proc(1) + Row("Explosion proc", Crossbow("volatileBoltExplosionProc"));
                case "FIRE_CROSSBOW_SIZZLING_VOLLEY":
                    return Proc(Crossbow("sizzlingVolleyProc")) +
                        Row("Volley firing time", Crossbow("sizzlingVolleyFireDuration"), "s") +
                        "Bolt count = floor(base bolts × attack speed), minimum 1.\n";
                case "FIRE_CROSSBOW_BLAZING_BOLA":
                    return Proc(1) + Row("Snare time before pull", Crossbow("blazingBolaSnareTime"), "s");
                case "FIRE_CROSSBOW_PYROBOLT": return Proc(1);
                case "FIRE_CROSSBOW_EXPLOSIVE_BLAST": return Proc(1);
                case "FIRE_CROSSBOW_SMOKE_BOMB": return Proc(1);
                case "FIRE_CROSSBOW_OVERHEATED_SYSTEMS":
                    return "";
                case "SPECIAL_BOMB":
                    return "";
                default: return null;
            }
        }
    }
}
