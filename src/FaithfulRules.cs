using System;
using System.Collections.Generic;
namespace LookingGlassExtensions
{
    internal static class FaithfulRules
    {
        internal static readonly HashSet<string> Ids=new HashSet<string>{"CopperGear","BrassScrews","MatterAccelerator","RadiantTimepiece","HermitsShawl","SecondHand","SpaciousUmbrella","TargetingMatrix","VengefulToaster","NoxiousSlime","TJetpack","CauterizingGreave","HasteningGreave","LeadersPennon","LongshotGeode","DrownedVisage","MeltingWarbler","CollectorsVision","AppraisersEye"};
        internal static bool Supports(string id)=>Ids.Contains(id);
        internal static double TierLinear(QCounts q,Func<string,double> f,string first,string extra)
        {
            double At(int count,string tier)=>count<=0?0:AdditionalItemRules.Linear(count,f(first+"."+tier),f(extra+"."+tier));
            return At(q.U,"UNCOMMON")+At(q.R,"RARE")+At(q.E,"EPIC")+At(q.L,"LEGENDARY");
        }
        internal static string Render(string id,QCounts q,Func<string,double> f,ContentState s)
        {
            int n=q.Total;
            double L(string first,string extra)=>AdditionalItemRules.Linear(n,f(first),f(extra));
            double Q(string first,string extra)=>TierLinear(q,f,first,extra);
            double H(string values)=>q.HighestTier==0?0:f(values+"."+new[]{"","UNCOMMON","RARE","EPIC","LEGENDARY"}[q.HighestTier]);
            double BuffWeighted(string prefix,string values)=>s.Count(prefix+"UncommonBuff")*f(values+".UNCOMMON")+s.Count(prefix+"RareBuff")*f(values+".RARE")+s.Count(prefix+"EpicBuff")*f(values+".EPIC")+s.Count(prefix+"LegendaryBuff")*f(values+".LEGENDARY");
            string R(string label,double v,string unit="")=>Display.Row(label,v,unit);
            string P(string label,double v)=>R(label,v*100,"%");
            string C(string label,double v,string unit="%")=>s.Available?R("Current "+label,v,unit):"";
            string N(string text)=>AdditionalItemRules.Note(text);
            switch(id)
            {
                case "CopperGear":return P("Attack speed inside the zone",L("attackSpeed","attackSpeedStacking"))+(q.QualityTotal>0?R("Kill-buff duration",Q("durationQualityValues","durationStackingQualityValues"),"s")+C("quality kill-buff attack speed",100*BuffWeighted("copperGearQuality","attackSpeedQualityValues")):"");
                case "BrassScrews":return P("Damage inside the zone",L("damage","damageStacking"))+(q.QualityTotal>0?R("Kill-buff duration",Q("durationQualityValues","durationStackingQualityValues"),"s")+C("quality kill-buff damage",100*BuffWeighted("brassScrewsQuality","damageQualityValues")):"");
                case "MatterAccelerator":return P("Shield fraction",f("shieldGain"))+P("Movement speed with shield or barrier",L("speed","speedStacking"))+(q.QualityTotal>0?C("quality shield-based movement speed",s.Count("matterAcceleratorQualityBuff"))+N("Quality speed uses current shield / level-scaled base health and the configured per-tier conversion, rounded down to whole percentage points."):"");
                case "RadiantTimepiece":return R("Additional eligible buff duration",L("duration","durationStacking")*(1+Q("durationQualityValues","durationStackingQualityValues")),"s")+N("Excludes debuffs, cooldowns, damage-over-time buffs and Faithful's configured blacklist.");
                case "HermitsShawl":
                    string shawl=R("Maximum Patience",L("maxBuffsSetting","maxBuffsStackingSetting"))+P("Damage per Patience",f("buffBehaviour.damage"))+R("Time to gain all Patience",f("buffCooldownSetting"),"s")+C("Patience damage",s.Count("buff")*f("buffBehaviour.damage")*100);
                    if(q.QualityTotal>0)shawl+=P("Block roll with enough Patience",1-(1-AdditionalItemRules.Clamp(f("blockChanceQuality"),0,.5))/(1+AdditionalItemRules.Clamp(f("blockChanceStackingQuality"),0,.5)*(q.QualityTotal-1)))+R("Patience consumed per block",H("blockCostQualityValues"))+R("Healing per block",Q("healQualityValues","healStackingQualityValues")," HP");
                    return shawl;
                case "SecondHand":return P("Grounded attack speed",L("attackSpeed","attackSpeedStacking"))+P("Grounded movement speed",L("speed","speedStacking"))+(q.QualityTotal>0?P("Additional charged attack speed",Q("boostAttackSpeedQualityValues","boostAttackSpeedStackingQualityValues"))+R("Base airborne grace",H("graceDurationQualityValues"),"s")+R("Boost delay",f("boostDelay"),"s"):"");
                case "SpaciousUmbrella":
                    double count=s.TeamCountKnown?s.TeamCount:n, size=f("size"),stack=f("sizeStacking");
                    double radius=count==1?size:count>1?size+(count*stack+Math.Log(count+1,Math.Pow(2,1/stack))*(count/4))/(count/4+1)-stack+count*.02:0;
                    return P("Team base Teleporter radius increase",radius)+(q.QualityTotal>0?R("Quality radius increase per step",Q("SizeQualityValues","SizeStackingQualityValues"),"%")+R("Step interval",f("IntervalQuality"),"s")+R("Maximum quality steps",f("MaxInstancesQuality")):"");
                case "TargetingMatrix":return R("Maximum earned marks",L("maxBuffs","maxBuffsStacking"))+P("Crit damage per earned mark",L("critDamage","critDamageStacking"))+C("earned critical damage",100*s.Count("targetingMatrixBuff")*L("critDamage","critDamageStacking"))+(q.QualityTotal>0?R("Quality splash targets",Q("targetsQualityValues","targetsStackingQualityValues"))+P("Quality splash damage",Q("damageQualityValues","damageStackingQualityValues"))+R("Quality splash radius",H("radiusQualityValues")," m"):"");
                case "VengefulToaster":return R("Vengeance duration",L("duration","durationStacking"),"s")+P("Damage per Vengeance",f("vengeanceBehaviour.damage"))+C("Vengeance damage",100*s.Count("vengeanceBuff")*f("vengeanceBehaviour.damage"))+(q.QualityTotal>0?P("Extra Vengeance roll",Math.Min(1,Q("chanceQualityValues","chanceStackingQualityValues")))+R("Quality search radius",H("radiusQualityValues")," m"):"");
                case "NoxiousSlime":return P("Damaging-debuff bonus",L("damage","damageStacking"))+R("Ordinary Blight chance",f("blightChance"),"% × attack proc")+(q.QualityTotal>0?R("Quality Blight chance",Q("blightChanceQualityValues","blightChanceStackingQualityValues"),"% × attack proc")+P("Quality Blight damage",Q("blightDamageQualityValues","blightDamageStackingQualityValues")):"");
                case "TJetpack":return R("Fuel capacity",L("fuelTimeSetting","fuelTimeStackingSetting"),"s")+R("Full refuel time",f("rechargeTimeSetting")*Math.Max(.1,1-(f("rechargeTimeReductionSetting")/100)*Math.Log(n,2)),"s")+(q.QualityTotal>0?P("Quality exhaust damage",Q("damageQualityValues","damageStackingQualityValues")):"");
                case "CauterizingGreave":return P("Maximum health increase",L("maxHealthBuff","maxHealthBuffStacking"))+R("Non-regeneration healing multiplier",f("healingNerf")*Math.Pow(f("healingNerfStacking"),n-1),"×");
                case "HasteningGreave":return R("Attack-speed multiplier",f("attackSpeedBuff")*Math.Pow(f("attackSpeedBuffStacking"),n-1),"×")+R("Damage multiplier",f("damageNerf")*Math.Pow(f("damageNerfStacking"),n-1),"×");
                case "LeadersPennon":return R("Ally aura radius",L("baseRadius","radiusStacking")," m")+P("Ally attack-speed bonus",L("attackSpeed","attackSpeedStacking"))+R("Ally base regeneration",L("regen","regenStacking")," HP/s")+(q.QualityTotal>0?R("Quality movement-speed buff duration",Q("durationQualityValues","durationStackingQualityValues"),"s"):"");
                case "LongshotGeode":return R("Distance threshold",q.QualityTotal>0?H("distanceQualityValues"):f("distanceThreshold")," m")+P("Damage increase beyond threshold",(1+AdditionalItemRules.Linear(q.B,f("damage"),f("damageStacking")))*(1+Q("damageQualityValues","damageStackingQualityValues"))-1);
                case "DrownedVisage":return R("Eligible-kill charge roll",Math.Min(100,L("chance","chanceStacking")),"%")+P("Ordinary kill charge",f("chargeAmount"))+P("Large/elite kill charge",f("largeChargeAmount"))+(q.QualityTotal>0?P("Additional quality charge over time",Q("chargeAmountQualityValues","chargeAmountStackingQualityValues")):"");
                case "MeltingWarbler":return R("Flat jump-power addition",1.75*L("jumpBoost","jumpBoostStacking"))+(q.QualityTotal>0?P("Quality airborne movement-speed bonus",Q("speedQualityValues","speedStackingQualityValues")):"");
                case "CollectorsVision":return R("Inspiration per eligible unique pickup",L("inspirationGain","inspirationGainStacking")+Q("inspirationGainQualityValues","inspirationGainStackingQualityValues"))+C("Inspiration",s.Count("inspirationBuff")," stacks")+C("Inspiration critical chance",s.Count("inspirationBuff"))+C("Inspiration critical damage",s.Count("inspirationBuff")*f("critDamageMult")*100);
                case "AppraisersEye":return R("Maximum Scrutinized stacks on target",L("maxDebuffs","maxDebuffsStacking"))+P("Additional crit damage taken per stack",f("critDamage"))+(q.QualityTotal>0?P("Quality explosion coefficient",Q("damageQualityValues","damageStackingQualityValues"))+N("Current Scrutinized stacks belong to the target, not the item holder."):"");
                default:return "";
            }
        }
    }
}
