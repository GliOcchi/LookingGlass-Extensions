using System;
using System.Collections.Generic;
namespace LookingGlassExtensions
{
    internal static class LostItemRules
    {
        internal static readonly HashSet<string> Ids=new HashSet<string>{"Augury","BabyToys","Balloon","BaneFlask","ChucklingFungus","HottestSauce","Nanobots","RelicOfDuality","Roulette","WeatherRadio","WickedStaff","PressurizedCanister","RockFruit","Roller"};
        internal static bool Supports(string id)=>Ids.Contains(id);
        internal static string Render(string id,int n,Func<string,double> f,ContentState s)
        {
            double L(string a,string b)=>AdditionalItemRules.Linear(n,f(a),f(b));
            string R(string label,double value,string units="")=>Display.Row(label,value,units);
            string P(string label,double v)=>R(label,v*100,"%");
            string N(string text)=>AdditionalItemRules.Note(text);
            switch(id)
            {
                case "Augury":return P("Damage absorption threshold",f("damageThreshold"))+R("Boss damage",f("bossDamage")*100,"% target max HP")+R("Base recharge",f("rechargeTime"),"s")+R("Proc coefficient",0)+N("Native charging/recharge durations depend on attack speed and are clamped; ordinary enemies use the native execution effect.");
                case "BabyToys":return R("Requested level reduction",f("levelsPerStack")*n)+N("Pending and retained level offsets are tracked by the native component; levels cannot fall below the native minimum.");
                case "Balloon":return P("Gravity reduction",Math.Min(f("maxGravityReduction"),L("gravityReduction","gravityReductionPerStack")));
                case "BaneFlask":return R("Bane damage per half-second tick",f("baneDamage")*.5*100,"% base")+P("Multiplier gain per other target debuff",f("damagePerDebuff"))+R("Duration",f("baneDuration"),"s")+R("Death spread radius",f("spreadRadius")," m")+N("The actual damage multiplier depends on debuffs currently on the enemy.");
                case "ChucklingFungus":return P("Healing per second",L("healPerSecond","healPerSecondPerStack"))+R("Healing radius addition",L("radius","radiusPerStack")," m + body radius");
                case "HottestSauce":return P("Impact damage",f("impactDamage"))+R("Burn multiplier",L("burnDamage","burnDamagePerStack"),"×")+R("Burn duration",f("burnDuration"),"s")+R("Radius",f("radius")," m")+R("Impact proc coefficient",0);
                case "Nanobots":return R("Armor",f("armorPerStack")*n)+N("Scrapper disassembly follows Starstorm2Lost's configuration.");
                case "RelicOfDuality":return R("Burn damage",L("burnDamage","burnDamagePerStack")*100,"% damage dealt × attack proc")+R("Freeze duration",f("freezeDuration"),"s")+R("Freeze cooldown",f("freezeCooldown"),"s");
                case "Roulette":return R("Rotation interval",f("spinInterval"),"s")+P("Damage / attack-speed / movement-speed mode bonus",L("bonus","bonusPerStack"))+R("Armor / crit mode bonus",L("bonus","bonusPerStack")*100)+R("Regeneration mode bonus",L("bonus","bonusPerStack")*10," HP/s")+N("Only the randomly selected mode is active at a time.");
                case "WeatherRadio":return P("Damage / attack speed / movement speed during a storm",L("stormBonus","stormBonusPerStack"))+(s.Available?P("Current storm stat bonus",s.Count("stormBuff")>0?L("stormBonus","stormBonusPerStack"):0):"");
                case "WickedStaff":return R("Zone radius",L("radius","radiusPerStack")," m")+R("Zone duration",L("duration","durationPerStack"),"s")+R("Enemy armor reduction",f("armorReduction"));
                case "PressurizedCanister":return R("Upward launch multiplier",f("launchStrength"),"× jump power")+R("Forward launch multiplier",f("forwardStrength"),"× movement speed");
                case "RockFruit":return N("Transmutes eligible pickups using the native drop pools; no passive stacking bonus.");
                case "Roller":return P("Projectile damage",f("damage"))+R("Knockback force",f("force"));
                default:return "";
            }
        }
    }
}
