using System;
using System.Collections.Generic;
namespace LookingGlassExtensions
{
    internal static class FortunesRules
    {
        internal static readonly HashSet<string> Ids=new HashSet<string>{"BrokenHeadphones","CounterfeitCurrency","DuctTape","FaultyTurbo","LethalInjection","LostRecord","Multitool","MultitoolConsumed","SprayCan","SprayCanConsumed","Polypore","Takeout","EnergyBar","MoonshineFlask"};
        internal static bool Supports(string id)=>Ids.Contains(id);
        internal static string Render(string id,int n,Func<string,double> f,ContentState s)
        {
            double L(string first,string extra)=>AdditionalItemRules.Linear(n,f(first),f(extra));
            string R(string label,double v,string unit="")=>Display.Row(label,v,unit);
            string P(string label,double v)=>R(label,v*100,"%");
            string C(string label,double v,string unit="%")=>s.Available?R("Current "+label,v,unit):"";
            string N(string text)=>AdditionalItemRules.Note(text);
            switch(id)
            {
                case "BrokenHeadphones":return R("Proc roll",f("chanceBase"),"%")+P("Blast damage",L("headphoneBaseDamage","headphoneDamageStack"))+R("Radius",L("headphoneRadiusBase","headphoneRadiusStack")," m")+R("Proc coefficient",.2);
                case "CounterfeitCurrency":return R("Experience per gold",f("experiencePerGoldPerStack")*n)+(s.TeamCountKnown?R("Experience multiplier for this team's copies",Math.Pow(1-f("experienceReductionPercentPerStack")/100,s.TeamCount),"×"):"")+N("The experience penalty counts qualifying player inventories on the same team.");
                case "DuctTape":return P("Healing increase below threshold",L("baseHealingIncrease","healingIncreasePerStack"))+P("Health threshold",f("healthThreshold"));
                case "FaultyTurbo":return R("Maximum Turbo buffs",L("maxStacks","maxStacksPerStack"))+P("Movement speed per Turbo buff",L("movespeedBonusPerInterval","movespeedBonusPerIntervalStack"))+C("Turbo movement speed",s.Count("bdFaultyTurbo")*L("movespeedBonusPerInterval","movespeedBonusPerIntervalStack")*100)+R("Gain interval",f("checkInterval"),"s")+R("Decay delay",f("decayDelay"),"s")+R("Decay interval",f("decayInterval"),"s");
                case "LethalInjection":return R("Injection roll",f("procChanceBase"),"%")+R("Duration",f("buffDuration"),"s")+P("Execution threshold gain per second",L("executePercentPerSecond","executePercentPerSecondStack"))+N("Current execution threshold belongs to the affected enemy; it is not an inventory-only stat.");
                case "LostRecord":
                    double amp=L("cooldownReduction","cooldownReductionStack");
                    return P("Other skills' remaining-cooldown refund",amp/(100+amp))+N("Divide by the activated skill's recharge stock. Requires a native recharge interval above 1s.");
                case "Multitool":return N("Consumed to reuse eligible interactables. Supported interactable types follow Fortunes' configuration.");
                case "MultitoolConsumed":case "SprayCanConsumed":return N("Consumed item; no remaining passive stacking bonus.");
                case "SprayCan":return R("Maximum uses",f("baseUses")*n)+(s.HasAmount?R("Current remaining uses",s.Amount):"")+R("Cooldown",f("baseCooldown"),"s")+R("Damage requirement",f("baseDamageRequirement"),"× base damage")+P("Spray damage",f("baseDamageCoefficient"))+R("Proc coefficient",0);
                case "Polypore":return R("Spore timer",f("basePolyporeTimer"),"s")+R("Pop radius",L("basePolyporePopRadius","basePolyporePopRadiusStack")," m")+R("Pop proc coefficient",0)+N("Damage depends on the target's active damage-over-time stacks; it is not a fixed inventory-only coefficient.");
                case "Takeout":return R("Regeneration while Potstickers are active",L("regenBase","regenStack")," HP/s")+C("Potsticker regeneration",s.Count("bdPotstickers")>0?L("regenBase","regenStack"):0," HP/s")+R("Burn damage while damage food is active",L("burnBase","burnStack")*.5*100,"% triggering hit")+P("Movement speed per noodle buff",L("mspdBase","mspdStack")/10)+C("noodle movement speed",L("mspdBase","mspdStack")*s.Count("bdNoodles")*10)+R("Buff duration",f("buffDuration"),"s");
                case "EnergyBar":return P("Movement speed per buff",f("speedBonus"))+R("Buff duration",f("buffDuration"),"s");
                case "MoonshineFlask":return P("Damage stored",f("basePercentageSaved"))+(s.HasAmount?R("Current stored damage",s.Amount," damage"):"")+R("Proc roll",f("chanceToHit"),"%")+R("Blast radius",f("baseRadius")," m")+R("Duration",f("buffDuration"),"s")+N("The released blast uses actual stored damage and the triggering attack's proc coefficient.");
                default:return "";
            }
        }
    }
}
