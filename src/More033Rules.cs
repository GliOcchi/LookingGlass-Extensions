using System;
using System.Collections.Generic;
using System.Text;
namespace LookingGlassExtensions
{
    internal sealed class MoreVector
    {
        internal readonly string Class,Field,Operation,Pair;
        internal readonly double[] Values;
        internal MoreVector(string id,string field,string operation,double[] values,string pair){Class=id;Field=field;Operation=operation;Values=values;Pair=pair;}
        internal double Highest(QCounts q)=>q.Highest(Values[0],Values[1],Values[2],Values[3]);
        internal double Sum(QCounts q)=>q.Sum(Values[0],Values[1],Values[2],Values[3]);
        internal double Get(QCounts q)
        {
            if(q.QualityTotal==0)return 0;
            double first=Highest(q),sum=Sum(q);
            switch(Operation)
            {
                case "Sum":return sum;
                case "Stack":return first+.5*(sum-first);
                case "StackMultiplier":return first+.5*(sum-first-(q.QualityTotal-1));
                case "Stacked":var extra=More033Data.Rows[Class+"."+Pair];return first+extra.Sum(q)-extra.Highest(q);
                default:return first;
            }
        }
    }
    internal static class More033Rules
    {
        private static readonly Dictionary<string,List<MoreVector>> groups=Build();
        private static Dictionary<string,List<MoreVector>> Build()
        {
            var result=new Dictionary<string,List<MoreVector>>(StringComparer.Ordinal);
            foreach(var row in More033Data.Rows.Values){if(!result.TryGetValue(row.Class,out var list))result.Add(row.Class,list=new List<MoreVector>());list.Add(row);}
            return result;
        }
        internal static double BeanExtraRoll(double baseline,double target)=>baseline>=1?0:Math.Max(0,(target-baseline)/(1-baseline));
        internal static double Value(string id,string field,QCounts q)=>More033Data.Rows[id+"."+field].Get(q);
        internal static double BaseNumber(string id,string field,double original,QCounts q)
        {
            double V(string name)=>Value(id,name,q);
            switch((id,field))
            {
                case ("Fork","percentDamageBonus"):return original+100*V("Damage")/q.Total;
                case ("ArmedBackpack","backpackDamageCoeff"):return original+V("BonusDamage")/q.Total;
                case ("Needles","needleStrikeChance"):return V("Chance");
                case ("Needles","needleStrikeCount"):return Math.Truncate(V("Count"));
                case ("MoltenCoin","procChance"):return Math.Max(original,V("Chance"));
                case ("UniversalCharger","baseCooldown"):return original/(1+V("TimerReduction")/100);
                case ("UraniumHorseshoe","movespeed"):case ("UraniumHorseshoe","jumpBoost"):return original+V("Bonus")/q.Total;
                case ("CrypticSource","baseRadius"):case ("CrypticSource","stackRadius"):return original*V("RadiusMult");
                case ("HuntersSigil","radius"):return Math.Max(original,V("Radius"));
                case ("JetBoots","baseDamage"):return Math.Max(original,V("Damage"));
                case ("JetBoots","jumpCooldown"):return V("Cooldown");
                case ("SwiftSkateboard","maxStacks"):return Math.Max(original,V("MaxStacks"));
                case ("ErraticGadget","procChance"):return Math.Max(original,V("ChainChance"));
                case ("GalvanicCore","stunChance"):return Math.Max(original,V("StunChance"));
                case ("GreenChocolate","damageThreshold"):return Math.Min(original,V("Threshold"));
                case ("GreenChocolate","buffDamage"):return Math.Max(original,V("BuffDamage"));
                case ("GreenChocolate","buffCrit"):return Math.Max(original,V("BuffCrit"));
                default:return original;
            }
        }
        private static readonly HashSet<string> InBase=new HashSet<string>{"Fork.Damage","ArmedBackpack.BonusDamage","Needles.Chance","Needles.Count","MoltenCoin.Chance","UniversalCharger.TimerReduction","UraniumHorseshoe.Bonus","CrypticSource.RadiusMult","HuntersSigil.Radius","JetBoots.Damage","JetBoots.Cooldown","SwiftSkateboard.MaxStacks","ErraticGadget.ChainChance","GalvanicCore.StunChance","GreenChocolate.Threshold","GreenChocolate.BuffDamage","GreenChocolate.BuffCrit","PortableReactor.ExtraDuration","CoffeeBag.DropChance"};
        internal static string Render(string id,QCounts q,int gadgetMode=0,bool includeBaseValues=false,QCounts? bestPlayer=null)
        {
            if(q.QualityTotal==0)return "";
            var text=new StringBuilder();
            if(groups.TryGetValue(id,out var rows))foreach(var row in rows)
            {
                string key=id+"."+row.Field;
                if(row.Operation=="PairOnly"||(!includeBaseValues&&InBase.Contains(key)))continue;
                if(id=="ErraticGadget"&&gadgetMode==2)continue;
                var counts=id=="GalvanicCore" && bestPlayer.HasValue && (row.Field=="Debuffs"||row.Field=="DebuffDuration"||row.Field=="ArcDamage")?bestPlayer.Value:q;
                double value=row.Get(counts);
                if(id=="UraniumHorseshoe"&&row.Field=="FallReduction")value=Math.Min(1,value);
                if(id=="BloodTester"&&row.Field=="Duration")value+=q.QualityTotal-1;
                if(id=="EarthboundVessel"&&(row.Field=="PerJump"||row.Field=="CritPerJump"||row.Field=="RegenPerJump"||row.Field=="SlowPerJump"))value*=1+.5*(q.QualityTotal-1);
                if((id=="FieldAccelerator"&&row.Field=="EnemySlow")||(id=="EarthboundVessel"&&row.Field=="SlowPerJump"))
                {
                    double points=id=="FieldAccelerator"?Math.Truncate(value):Math.Round(value,MidpointRounding.ToEven);
                    points=Math.Min(90,points);value=100*points/(100+points);
                }
                if(key=="Needles.Count"||key=="DetritiveTrematode.Targets")value=Math.Truncate(value);
                if(key=="StrangeCan.Applied")value=Math.Round(value,MidpointRounding.ToEven);
                text.Append(Format(id,row.Field,value));
            }
            if(id=="ErraticGadget"&&gadgetMode==2)text.Append(AdditionalItemRules.Note("Squared's damage-only mode disables on-hit Gadget chains, remote strikes and their chest-opening rolls."));
            if(id=="Diary")text.Append(AdditionalItemRules.Note("Quality Diary consumption also grants a random item of that Diary's quality; normal Diaries are consumed first."));
            if(id=="NkotasHeritage")text.Append(AdditionalItemRules.Note("World-drop rewards inherit your highest Heritage quality; AI direct rewards are unchanged."));
            if(id=="RitualHelmet")text.Append(AdditionalItemRules.Note("Actual stun scales with speed above sprint speed and is capped at 6s."));
            if(id=="HexOfPatience")text.Append(AdditionalItemRules.Note("Outside-zone damage grows by ×1.125 every 10s; additional debuff/execution rolls occur every 3s."));
            if(id=="HexOfRain")text.Append(Display.Row("Effective copies for difficulty scaling",q.B+Value(id,"Stacks",q)));
            return text.ToString();
        }
        private static string Format(string id,string field,double value)
        {
            string label=Label(id,field),units="";double scale=1;
            switch(field)
            {
                case "Size":case "GoldMultiplier":case "DamageMult":case "FallMultiplier":scale=1;units="×";break;
                case "MoveSpeed":case "ProjectileSpeed":case "DamageTaken":case "OverchargeDamage":case "AttackSpeedPerStack":case "ExtraGold":case "HarshPenalty":case "Reduction":case "UnseenDamage":case "Share":case "HealFraction":case "MaxBlood":case "ExtraHealPerTick":case "FallReduction":case "ChargePerKill":case "HealthCost":case "Regen":case "AllyDamage":case "PerJump":scale=100;units="%";break;
                case "Shared":scale=id=="Needles"?1:100;units="%";break;
                case "RushGold":scale=100;units="% health spent as gold";break;
                case "AttackSpeed":scale=id=="FieldAccelerator"?1:100;units="%";break;
                case "Damage":scale=id=="HexOfHaunting"?1:id=="StainedScimitar"?1:100;units=id=="StainedScimitar"?"×":"%";break;
                case "Bonus":scale=id=="HexOfMimicry"?1:100;units="%";break;
                case "Chance":scale=id=="Malice"?100:1;units="%";value=Math.Min(value,id=="Malice"?.9:id=="LightningOnKill"?90:100);break;
                case "Radius":scale=id=="GreaterWarbanner"||id=="WhiteFlag"?100:1;units=scale==100?"% increase":" m";break;
                case "Duration":case "Window":case "ExtraLife":case "ExtendOthers":case "DebuffDuration":case "ShareDuration":case "Stun":case "RamStun":case "SlamStun":case "MoltenDuration":case "ExtraDuration":case "BaseStun":case "Immune":case "RegenDelay":case "RestoreDelay":case "Recharge":case "Interval":case "HuntedLinger":case "PinDuration":case "Espresso":case "Refund":units="s";break;
                case "BlastRadius":case "ExplosionRadius":case "CloudRadius":case "SlamRadius":case "ShareRadius":case "AuraRadius":case "PullRange":case "BurstRadius":case "QuakeRadius":case "WaveRadius":case "Range":case "Height":case "TrailWidth":case "Vision":case "RadiusPerStack":units=" m";break;
                case "RamDamage":case "SlamDamage":case "ExplosionDamage":case "ArcDamage":case "MaxStomp":case "BlastBase":scale=100;units="% base";break;
                case "WaveDamage":scale=100;units="% stored blood";break;
                case "BlastAbsorbed":scale=100;units="% absorbed damage";break;
                case "FireDamage":case "TrailDamage":scale=100;units="% base coefficient";break;
                case "CloudDamage":scale=100;units="% base / s";break;
                case "AuraBurn":scale=100;units="% base";break;
                case "BeatDamage":case "BuffDamage":scale=100;units="%";break;
                case "Barrier":if(id=="HexOfOssification")value-=1;scale=100;units="% max HP";break;
                case "DropChance":scale=100;units="%";break;
                case "WoundDamage":scale=100;units="% triggering hit over 4s";break;
                case "DamagePerSecond":scale=100;units="% max HP / s initially";break;
                case "RegenPerJump":units=" HP/s";break;
                case "Kick":units=" m/s";break;
                case "Stolen":units="× lost healing";break;
                case "ExtraCurse":units=" curse scaling";break;
                case "Stacks":return "";
                default:
                    if(field.EndsWith("Chance",StringComparison.Ordinal)||field=="Crit"||field=="CritPerJump"||field=="BuffCrit"||field=="PinnedDamage"||field=="HuntedDamage"||field=="EnemySlow"||field=="ExtraPenalty"||field=="BonusPerBrand"||field=="SlowPerJump"){units="%";if(field.EndsWith("Chance",StringComparison.Ordinal))value=Math.Min(100,value);}
                    break;
            }
            return Display.Row(label,value*scale,units);
        }
        private static string Label(string id,string field)
        {
            switch(id+"."+field)
            {
                case "Fork.HitsToPin":return "Hits on the same enemy to pin";
                case "Fork.PinnedDamage":return "Additional damage taken while pinned";
                case "BloodTester.Duration":return "Blood Rush duration";
                case "BloodTester.MoveSpeed":return "Movement speed during Blood Rush";
                case "BloodTester.AttackSpeed":return "Attack speed during Blood Rush";
                case "BloodTester.Damage":return "Damage during Blood Rush";
                case "BloodTester.Armor":return "Armor during Blood Rush";
                case "CoffeeBag.DropChance":return "Nominal bean chance at proc 1 (independent rolls)";
                case "CoffeeBag.Espresso":return "All-skill cooldown refund at the bean threshold";
                case "Needles.Shared":case "VileCenser.Shared":return "Damage copied to linked targets";
                case "StainedScimitar.Damage":return "Blade damage multiplier";
                case "HexOfHaunting.Damage":return "Poltergeist damage bonus";
                case "HexOfMimicry.Bonus":return "Mimic damage and movement-speed bonus";
                case "HexOfOssification.Barrier":return "Additional enemy barrier grant on kill";
                case "HexOfPain.ExtraCurse":return "Additional curse coefficient (not health-loss percent)";
                case "HexOfLeaping.ExtraPenalty":return "Extra jump-height loss per jump";
                case "HexOfPatience.DamagePerSecond":return "Additional damage outside charging zone";
                case "HexOfFamine.Reduction":return "Healing reduction";
                case "EarthboundVessel.PerJump":return "Movement speed / attack speed / damage per unused jump";
                case "EarthboundVessel.CritPerJump":return "Critical chance per unused jump";
                case "EarthboundVessel.RegenPerJump":return "Regeneration per unused jump";
                case "EarthboundVessel.SlowPerJump":return "Grounded enemy slow per unused jump";
                case "CloakingHeadband.Bonus":return "First-strike damage bonus before crit";
                case "LowQualitySpeakers.FallMultiplier":return "Enemy landing-damage multiplier";
                case "UraniumHorseshoe.MaxStomp":return "Maximum landing stomp damage";
                case "WatchMetronome.BeatDamage":return "Damage bonus during the beat window";
                case "WatchMetronome.Window":return "Beat-window duration";
                case "MIDAS.RushGold":return "Gold per kill during Gold Rush";
                case "FieldAccelerator.EnemySlow":return "Enemy-slow contribution (team uses highest)";
                case "GalvanicCore.Debuffs":return "Random debuffs per raze (best player quality)";
                case "GalvanicCore.DebuffDuration":return "Random debuff duration (best player quality)";
                case "GalvanicCore.ArcDamage":return "Raze lightning damage (best player holder)";
                case "MoltenCoin.Gold":return "Flaming-coin gold before difficulty scaling";
                case "DroidHead.ExtraDroneChance":return "Extra native summon-attempt chance";
            }
            var result=new StringBuilder();foreach(char c in field){if(char.IsUpper(c)&&result.Length>0)result.Append(' ');result.Append(c);}return result.ToString();
        }
    }
}
