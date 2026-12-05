using System;
using System.Collections.Generic;

namespace LookingGlassExtensions
{
    internal static class SurvivorSkillRules
    {
        internal static readonly Dictionary<string, string> ZeroNames = new Dictionary<string, string>
        {
            ["PRIMARY"] = "Twin Bolts", ["SECONDARY"] = "Piercing Volley",
            ["BOLT"] = "Arrowstorm", ["SALVE"] = "Salvo", ["DISENGAGE"] = "Disengage",
            ["UTILITY"] = "Shadow Dive", ["HOOK"] = "Hunter Hook", ["GLIDE"] = "Shadow Glide",
            ["HUNT"] = "Flame Grave", ["SPECIAL"] = "Shadow Recall", ["APEX"] = "Wild Hunt",
            ["PASSIVE"] = "Boldness"
        };

        internal static string Honey(string id, Func<string, double> read, bool showProc)
        {
            double V(string state, string field) => read("HoneyMod." + state + "::" + field);
            string Row(string label, double value, string units = "") => Display.Row(label, value, units);
            string Damage(string label, double value) => Display.Row(label, value * 100, "% base damage", "cIsDamage");
            string Proc() => showProc ? Row("Proc Coefficient", 1) : "";
            switch (id)
            {
                case "BANANA":
                    return "Throw an arcing banana that bursts on impact.\n\n" +
                        Damage("Damage", V("ThrowBanana", "DamageCoefficient")) +
                        Row("Blast radius", 3, " m") +
                        Row("Nominal rate", 60 / V("ThrowBanana", "BaseDuration"), " RPM × attack speed") + Proc();
                case "BUNCH":
                    return "Throw a spread of bananas.\n\n" +
                        Damage("Damage per banana", V("BananaBunch", "DamageCoefficient")) +
                        Row("Bananas", V("BananaBunch", "Count")) +
                        Row("Spread", V("BananaBunch", "Spread"), "°") + Proc();
                case "PEEL":
                    return "Throw a banana peel trap. Triggers once when an enemy approaches, dealing damage and stunning.\n\n" +
                        Damage("Trap damage", V("ThrowBananaPeel", "DamageCoefficient")) +
                        Row("Arming time", 0.5, "s") + Row("Lifetime", 15, "s") +
                        Row("Trigger radius", 3, " m") + Row("Blast radius", 5, " m") + Proc();
                case "POUND":
                    return "Slam the ground, launching nearby enemies.\n\n" +
                        Damage("Slam damage", V("GroundPound", "DamageCoefficient")) +
                        Row("Radius", V("GroundPound", "Radius"), " m") + Proc();
                case "LEAP":
                    return "Leap forward and damage nearby enemies on landing.\n\n" +
                        Damage("Landing damage", V("GorillaLeap", "LandDamageCoefficient")) +
                        Row("Radius", V("GorillaLeap", "LandRadius"), " m") +
                        Row("Maximum leap time", V("GorillaLeap", "MaxDuration"), "s") + Proc();
                case "RUSH":
                    return "Charge on all fours. Steer into enemies to hit and knock them back repeatedly.\n\n" +
                        Damage("Damage per pulse", V("FourLegRush", "HitDamageCoefficient")) +
                        Row("Pulse interval", V("FourLegRush", "HitInterval"), "s") +
                        Row("Duration", V("FourLegRush", "Duration"), "s") +
                        Row("Movement-speed multiplier", V("FourLegRush", "SpeedMultiplier"), "×") + Proc();
                case "CHESTBEAT":
                    return "Beat your chest to heal and empower yourself.\n\n" +
                        Row("Healing", V("ChestBeat", "HealFraction") * 100, "% full health") +
                        Row("Duration", V("ChestBeat", "BuffDuration"), "s") +
                        Row("Movement speed", V("ChestBeat", "MoveSpeedBonus") * 100, "%") +
                        Row("Maximum health", V("ChestBeat", "HealthBonus") * 100, "%") +
                        Row("Damage", V("ChestBeat", "DamageBonus") * 100, "%");
                case "PASSIVE_ENERGY":
                    return "With Banana Energy selected, firing these skills reduces Chest Beat's remaining cooldown.\n\n" +
                        Row("Banana Toss refund", V("ThrowBanana", "EnergyRefund"), "s per use") +
                        Row("Banana Bunch refund", V("BananaBunch", "EnergyRefund"), "s per use");
                case "PASSIVE_FUR":
                    return "Gain <style=cIsHealing>50 armor</style> while below <style=cIsHealth>50% combined health</style>.";
                default: return null;
            }
        }

        internal static string Zero(string id, Func<string, double> read, bool showProc)
        {
            double V(string field) => read("ZeroHunter.HunterBalance::" + field);
            double A(string field) => read("ZeroHunter.ZeroApex::" + field);
            string Row(string label, double value, string units = "") => Display.Row(label, value, units);
            string Damage(string label, double value) => Display.Row(label, value * 100, "% base damage", "cIsDamage");
            string Proc(double value) => showProc ? Row("Proc Coefficient", value) : "";
            switch (id)
            {
                case "PRIMARY":
                    return "Alternate freely aimed shots from both hand crossbows. Direct hits build Boldness.\n\n" +
                        Damage("Damage per bolt", 0.7) + Row("Nominal rate", 300, " RPM × attack speed") + Proc(1);
                case "SECONDARY":
                    return "Fire both crossbows together. Each bolt pierces enemies and inflicts one Bleed stack. Terrain stops the bolts.\n\n" +
                        Row("Bolts", 2) + Damage("Damage per bolt", V("PierceDamage")) + Proc(0.7);
                case "BOLT":
                    return "Hold Secondary to spray bolts in a broad cone. Release to stop; recharge begins afterwards.\n\n" +
                        Damage("Damage per bolt", V("StormDamage")) +
                        Row("Nominal rate", V("StormRate"), " bolts/s × attack speed") +
                        Row("Maximum duration", V("StormDuration"), "s") +
                        Row("Horizontal spread", V("StormAngle"), "°") + Proc(0.4);
                case "SALVE":
                    return "Release early for a five-bolt fan. Fully charge for one heavy bolt that stuns the first target for 1s. Moving while drawing is slower.\n\n" +
                        Damage("Fan damage per bolt", A("SalveDamage")) +
                        Damage("Charged damage", A("ChargedDamage")) +
                        Row("Full charge", A("ChargeTime"), "s / attack speed") +
                        "Proc coefficients: <style=cIsDamage>0.7 per fan bolt / 1 charged</style>.\n";
                case "DISENGAGE":
                    return "Leap backwards. A blast at takeoff stuns nearby enemies for 1s. Terrain blocks the blast.\n\n" +
                        Damage("Blast damage", V("DisengageDamage")) +
                        Row("Radius", V("DisengageRadius"), " m") +
                        Row("Approximate horizontal leap", V("DisengageDistance"), " m") + Proc(1);
                case "UTILITY":
                    return "Dash in your movement direction, slowing a fall. Gain <style=cIsUtility>cloak and +100% movement speed for 3s</style>. Attacking breaks cloak. Afterwards gain <style=cIsDamage>+25% damage for 2s</style>. Recharge begins when cloak ends.\n\n" +
                        Row("Dash distance", V("DiveSpeed"), " m");
                case "HOOK":
                    return "Hold Utility to fire a terrain-only hook. Swing and steer as it pulls you in. Release to detach; it also detaches near the anchor.\n\n" +
                        Row("Range", V("HookRange"), " m") +
                        Row("Pull speed", V("HookPullSpeed"), " m/s") +
                        Row("Automatic detach distance", V("HookArriveDistance"), " m") +
                        Row("Miss cooldown", V("HookMissCooldown"), "s");
                case "GLIDE":
                    return "Spread shadow wings and glide until landing. Press again to fold them. Available jumps also boost you in your aim direction. Recharge begins after gliding.\n\n" +
                        Row("Maximum descent speed", V("GlideFall"), " m/s") +
                        Row("Jump boost", V("GlideBoost"), " m/s");
                case "HUNT":
                    return "Direct bolts leave up to <style=cIsUtility>10 shadows per enemy for 15s</style>. Detonate marked enemies and inflict stronger, longer burns with more shadows. Requires a shadow.\n\n" +
                        Damage("Burst base damage", V("HuntBurnBase")) +
                        Damage("Additional burst per shadow", V("HuntBurnPerStack")) + Proc(1);
                case "SPECIAL":
                    return "Direct bolts leave up to <style=cIsUtility>10 shadows per enemy for 15s</style>. Recall them through enemies; terrain stops each return. Returns inherit their original hit's crit. Requires a shadow.\n\n" +
                        Damage("Damage per return", 1.5) + Proc(0.5) +
                        Row("Healing", 10, "% actual recall damage");
                case "APEX":
                    return "Empower your attacks and movement. Critical hits refund recharge even outside the buff; refunds earned during it count toward the subsequent cooldown.\n\n" +
                        Row("Duration", A("Duration"), "s") +
                        Row("Attack speed", A("AttackBonus") * 100, "%") +
                        Row("Movement speed", A("MoveBonus") * 100, "%") +
                        Row("Critical damage", A("CritBonus") * 100, " percentage points") +
                        Row("Refund per critical hit", A("CritRefund"), "s");
                case "PASSIVE":
                    return "Direct primary hits grant <style=cIsDamage>+4% damage dealt and taken</style> per Boldness stack. Stacks last <style=cIsUtility>3s</style>, up to <style=cIsUtility>5</style>. Further primary hits refresh all stacks.";
                default: return null;
            }
        }
    }
}
