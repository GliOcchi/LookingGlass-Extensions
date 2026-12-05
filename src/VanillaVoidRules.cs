using System;
using System.Collections.Generic;
namespace LookingGlassExtensions
{
    internal static class VanillaVoidRules
    {
        internal static readonly HashSet<string> Ids=new HashSet<string>{"AbyssalAdze","ClockworkMechanism","ConsumedClockworkMechanism","CorrosiveCore","CryoCanister","CrystalLotus","DashQuill","EmptyVials","EnhancementVials","ExeBlade","ExtraterrestrialExhaust","LensOrrery","ShatteredVials","VoidFin","VoidShell"};
        internal static bool Supports(string id)=>Ids.Contains(id);
        internal static string Render(string id,int n,Func<string,double> f,ContentState s)
        {
            double L(string a,string b)=>AdditionalItemRules.Linear(n,f(a),f(b));
            string R(string label,double v,string units="")=>Display.Row(label,v,units);
            string P(string label,double v)=>R(label,v*100,"%");
            string N(string text)=>AdditionalItemRules.Note(text);
            switch(id)
            {
                case "AbyssalAdze":return P("Maximum damage bonus against injured targets",L("baseDamageBuff","stackingBuff"))+N("Actual bonus scales with the victim's missing combined-health fraction.");
                case "ClockworkMechanism":
                    if(f("itemVariant")==0)return R("Items for this holder per eligible stage",L("itemsPerStage","itemsPerStageStacking"));
                    if(f("itemVariant")==1)return R("Additional interactable credits",L("directorBuff","stackingBuff"))+R("Break cooldown",f("breakCooldown"),"s")+N("Credit calculation uses the native team total at stage start.");
                    return R("Credit scaling per-copy parameter",f("directorMultiplierStacking"))+R("Base credit parameter",f("directorMultiplier"))+R("Copies consumed by the stage variant",f("variantBreakAmount"))+N("Final stage credits depend on the configured per-player/additive/multiplicative mode and available copies when the stage starts.");
                case "ConsumedClockworkMechanism":case "EmptyVials":case "ShatteredVials":return N("Consumed transformation item; no passive stat multiplier is added by further copies.");
                case "CorrosiveCore":return P("Drown coefficient per 10% slow",L("baseDamageDot","stackingDamageDot"))+N("Damage uses the qualifying attacker's damage and the target's actual slow state.");
                case "CryoCanister":return P("On-kill blast damage",L("baseDamageAOE","stackingDamageAOE"))+R("Blast radius addition",L("aoeRangeBase","aoeRangeStacking")," m + victim radius")+R("Chill duration",L("slowDuration","slowDurationStacking"),"s")+P("Maximum configured slow",f("slowPercentage"))+R("Chill stacks to freeze",f("requiredStacksForFreeze"))+R("Chill stacks to freeze a boss",f("requiredStacksForBossFreeze"))+R("Proc coefficient",f("cryoCoefficient"));
                case "CrystalLotus":return R("Effect duration",f("LotusDuration"),"s")+(f("LotusVariant")==1?P("Barrier per pulse",f("barrierAmount"))+R("Pulse-count contribution",n*Math.Truncate(f("pulseCountStacking"))):P("Configured slow",f("LotusSlowPercent")))+N("The native behavior selects the largest qualifying holder's count; pulse timing follows actual Teleporter charge.");
                case "DashQuill":return R("Air dashes",f("dashesPerStack")*n)+R("Dash velocity",f("dashVelocity"))+R("Short-hop velocity",f("shorthopVelocity"));
                case "EnhancementVials":return R("Vials held before transformation",n)+R("Stage refresh amount",f("refreshAmount"))+N("Low health consumes/transforms the available vials. Refill behavior follows the configured item variant and regeneration option.");
                case "ExeBlade":return R("Additional elite-kill activations",Math.Ceiling(Math.Max(0,f("additionalProcs")*n)))+R("Activation spacing",f("deathDelay"),"s")+P("Elite-kill blast damage",f("baseDamageAOEExe"))+R("Blast radius",f("aoeRangeBaseExe")," m")+R("Blast proc coefficient",f("bladeCoefficient"));
                case "ExtraterrestrialExhaust":return R("Damage per rocket",L("rocketDamage","rocketDamageStacking"),"% base")+R("Cooldown seconds per rocket",f("secondsPerRocket"),"s")+R("Rocket proc coefficient",f("exhaustCoefficient"))+N("Rocket count = ceiling of the activated skill's native recharge interval / seconds per rocket; native special cases still apply.");
                case "LensOrrery":
                    if(f("itemVariant")==0)return R("Maximum damage buffs",f("buffStacksPerCount")*n)+P("Damage per Orrery buff",f("buffDamageBonus"))+(s.Available?P("Current Orrery damage bonus",s.Count("OrreryDamageBonus")*f("buffDamageBonus")):"");
                    return R("Flat critical chance",f("baseCrit"),"%")+P("Additional effectiveness of ordinary Glasses",L("newLensBonus","newStackingLensBonus"))+R("Additional critical levels",f("additionalCritLevels")*n)+P("Chance multiplier per extra critical level",L("critModifier","critModifierStacking"));
                case "VoidFin":return R("Midair enemy kicks",L("baseKicks","stackingKicks"))+P("Direct kick damage",L("baseDamage","stackingDamage"))+P("Nearby blast damage",L("baseAOEDamage","stackingAOEDamage"))+R("Kick search radius addition",f("kickRange")," m + body radius");
                case "VoidShell":return R("Normal/common relative weight",f("ShellTier1Weight"))+R("Normal/uncommon relative weight",f("ShellTier2Weight")*n)+R("Normal/legendary relative weight",f("ShellTier3Weight")*n*n)+R("Void/common relative weight",f("ShellTier1VoidWeight"))+R("Void/uncommon relative weight",f("ShellTier2VoidWeight")*n)+R("Void/legendary relative weight",f("ShellTier3VoidWeight")*Math.Pow(n,2.05))+N("Weights are normalized over non-empty drop pools; they are not independent percentage chances.");
                default:return "";
            }
        }
    }
}
