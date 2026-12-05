using System;

namespace LookingGlassExtensions
{
    internal struct MoreQualityState
    {
        internal bool Available, Active;
        internal int Stacks, TeamTier;
        internal double TeamValue;
    }
    // MoreQuality 0.1.0: constants are independently checked against the installed assembly.
    internal static class MoreQualityRules
    {
        internal static double Value(string id,string field,QCounts q,bool sum=false)
        {
            var v=MoreQualityValues.Get(id,field);
            return sum?q.Sum(v[0],v[1],v[2],v[3]):q.Highest(v[0],v[1],v[2],v[3]);
        }
        internal static double Stacked(string id,string first,string per,QCounts q) => Value(id,first,q)+Value(id,per,q,true)-Value(id,per,q);
        // Changes only the values passed to our formatter, never the original mod's fields.
        internal static double BaseNumber(string id,string field,double original,QCounts q)
        {
            double H(string f)=>Value(id,f,q); double S(string f)=>Value(id,f,q,true);
            switch((id,field))
            {
                case ("Fork","percentDamageBonus"): return original+100*S("Damage")/q.Total;
                case ("ArmedBackpack","backpackDamageCoeff"): return original+S("BonusDamage")/q.Total;
                case ("Needles","needleStrikeChance"): return H("Chance");
                case ("Needles","needleStrikeCount"): return H("Count");
                case ("MoltenCoin","procChance"): return Math.Max(original,H("Chance"));
                case ("UniversalCharger","baseCooldown"): return original/(1+S("TimerReduction")/100);
                case ("UraniumHorseshoe","movespeed"): case ("UraniumHorseshoe","jumpBoost"): return original+S("Bonus")/q.Total;
                case ("CrypticSource","baseRadius"): case ("CrypticSource","stackRadius"): return original*(q.L>0?2:1);
                case ("HuntersSigil","radius"): return Math.Max(original,H("Radius"));
                case ("JetBoots","baseDamage"): return Math.Max(original,H("Damage"));
                case ("JetBoots","jumpCooldown"): return H("Cooldown");
                case ("SwiftSkateboard","maxStacks"): return Math.Max(original,H("MaxStacks"));
                case ("ErraticGadget","procChance"): return Math.Max(original,H("ChainChance"));
                case ("GalvanicCore","stunChance"): return Math.Max(original,H("StunChance"));
                case ("GreenChocolate","damageThreshold"): return Math.Min(original,H("Threshold"));
                case ("GreenChocolate","buffDamage"): return Math.Max(original,H("BuffDamage"));
                case ("GreenChocolate","buffCrit"): return Math.Max(original,H("BuffCrit"));
                case ("PortableReactor","invulnTime"): return original; // The complete duration is formatted below (AI uses /4).
                default: return original;
            }
        }
        internal static string Render(string id,QCounts q,Func<string,double> f,MoreQualityState state,int gadgetMode,bool player=true)
        {
            if(q.QualityTotal==0)return "";
            double H(string k)=>Value(id,k,q); double S(string k)=>Value(id,k,q,true);
            double K(string a,string b)=>Stacked(id,a,b,q);
            string R(string label,double n,string unit="")=>Display.Row(label,n,unit);
            string P(string label,double n)=>R(label,n*100,"%");
            string Note(string s)=>Display.Stack(s)+"\n";
            string Current(string label,double n,string unit="%")=>state.Available?R("Current "+label,n,unit):"";
            switch(id)
            {
                case "ArmedBackpack": return R("Missile blast radius",H("Radius")," m")+R("Missile visual scale",H("Size"),"×")+(q.L>0?Note("Legendary missile maximum velocity: ×0.6."):"");
                case "BloodTester": return R("Blood Rush duration",H("Duration")+q.QualityTotal-1,"s")+P("Movement speed during Blood Rush",H("MoveSpeed"))+P("Attack speed during Blood Rush",H("AttackSpeed"))+P("Damage during Blood Rush",H("Damage"))+R("Armor during Blood Rush",H("Armor"))+Current("Blood Rush movement speed",state.Active?H("MoveSpeed")*100:0);
                case "CoffeeBag": return R("Extra independent bean roll",Math.Max(0,(H("DropChance")-f("procChance"))/(1-f("procChance")))*100,"% × attack proc")+R("All-skill refund at "+Display.N(f("maxStax"))+"+ bean buffs",S("Espresso"),"s")+Current("bean attack speed",state.Stacks*f("atkSpeedBonus")*100)+Current("bean movement speed",state.Stacks*f("moveSpeedBonus")*100)+Note("Base and extra rolls are independent; both can drop a bean.")+(q.L>0?Note("Legendary beans gravitate toward their owner."):"");
                case "DetritiveTrematode": return R("Infestation spread targets on death",S("Targets"))+R("Infestation spread radius",H("Range")," m");
                case "Diary": return Note("After normal Diaries are consumed, one quality Diary grants one random item of its own quality.");
                case "Fork": return ""; // All damage already included in the combined base row.
                case "GuardingAmulet": return P("Barrier from a reduced rear hit",S("Barrier"))+(q.L>0?R("Attacker stun duration",1,"s"):"");
                case "Malice": return P("Extra-hop roll (each hop)",Math.Min(.9,S("Chance")))+R("Maximum extra hops",H("MaxHops"));
                case "MoltenCoin": return R("Burning-kill gold before difficulty scaling",S("Gold"));
                case "Needles": return q.L>0?Note("Legendary needles apply bleed."):"";
                case "UniversalCharger": return q.L>0?Note("Also refreshes the other eligible secondary, utility and special skills."):"";
                case "UraniumHorseshoe": return (q.HighestTier>=3?Note("Ignores fall damage."):"")+(q.L>0?Note("Landing at 20–60+ vertical speed: 150–600% base damage; 10 m radius; proc 1; stuns."):"");
                case "X4": return R("Random Stim chance per secondary use",Math.Min(100,K("Chance","ChancePerStack")),"%")+R("Effects per successful use",q.L>0?2:1)+R("Timed Stim duration",5,"s")+Note("Pool: +30 armor, +30% movement speed, +25% damage, +20% crit, +10 HP/s, or 10% barrier.");
                case "CrypticSource": return R("Utility refund per nearby enemy",S("Refund"),"s")+R("Maximum utility refund per burst",3*S("Refund"),"s");
                case "FieldAccelerator": return P("Charge per eligible kill",Math.Max(f("chargePerKill"),H("ChargePerKill")))+R("Charging-zone attack speed from these copies",S("AttackSpeed"),"%")+Current("charging-zone attack speed",state.Stacks);
                case "HuntersSigil": return R("Crit from this holder's quality Sigils",S("Crit"),"%")+Current("Sigil crit (best holder on team)",state.Active?state.TeamValue:0);
                case "JetBoots": return R("Rocket jumps per recharge",q.L>0?2:1);
                case "LightningOnKill": return R("Jellyfish chance on kill",Math.Min(90,K("Chance","ChancePerStack")),"% before luck")+R("Jellyfish blast damage",H("Damage")*100,"% base")+R("Jellyfish blast radius",H("Radius")," m")+R("Jellyfish proc coefficient",1);
                case "LowQualitySpeakers": return R("Launch height",H("Height")," m")+R("Landing damage multiplier",q.L>0?2:1,"×")+Note("Landing damage: max(0, impact speed − 20) / 60 × enemy max HP; bosses capped at 10%; proc 0.");
                case "StrangeCan": return R("Spread radius per Intoxicate on victim",H("RadiusPerStack")," m + 2 m")+R("Intoxicate stacks applied on death",K("Applied","AppliedPerStack"))+Note("Spreads Intoxicate; the visual explosion deals no separate blast damage.");
                case "WatchMetronome": return P("Damage while charged",S("Damage"))+Current("charged damage bonus",state.Active?100*S("Damage"):0);
                case "DroidHead": return R("Additional drone lifetime",H("ExtraLife"),"s")+R("Extra summon attempt chance",Math.Min(100,S("ExtraDroneChance")),"% before luck")+R("Lifetime added to tracked drones",H("ExtendOthers"),"s")+Note("The extra summon still uses Starstorm2's own spawn conditions and roll.");
                case "ErraticGadget": return gadgetMode==2?Note("Squared removes on-hit Gadget lightning; its chain chance and remote-strike bonus are inactive."):R("Remote strike chance per Gadget strike",Math.Min(100,K("RemoteChance","RemoteChancePerStack")),"% before luck")+Note("A remote strike cannot trigger another remote strike.");
                case "GalvanicCore":
                    var team=new QCounts().Add(state.TeamTier,1);
                    return P("Additional damage against razed targets",S("DamageTaken"))+(state.Available && state.TeamTier>0?R("Random debuffs per raze (best player quality)",Value(id,"Debuffs",team))+R("Random debuff duration",Value(id,"DebuffDuration",team),"s"):Note("Random raze debuffs use the highest-quality Core held by any player."));
                case "GreenChocolate": return Current("Chocolate damage bonus",state.Active?100*Math.Max(f("buffDamage"),H("BuffDamage")):0)+Current("Chocolate critical chance",state.Active?Math.Max(f("buffCrit"),H("BuffCrit")):0);
                case "Insecticide": return R("Instant-kill chance per poison tick",Math.Min(100,K("KillChance","KillChancePerStack")),"% before luck")+Note("Does not instantly kill bosses.");
                case "NkotasHeritage": return Note("World item rewards use your highest Heritage quality; AI direct rewards are unchanged.");
                case "PortableReactor": return R("Additional stage-start duration",H("ExtraDuration"),"s")+R("Combined stage-start duration",(player?f("invulnTime"):f("invulnTime")/4)+(q.Total-1)*f("stackingInvuln")+H("ExtraDuration"),"s")+P("Damage while Reactor is active",S("Damage"))+Current("Reactor damage bonus",state.Active?100*S("Damage"):0)+(q.L>0?Note("Affordable chests opened while active gain one additional drop."):"");
                case "SwiftSkateboard": return P("Attack speed per kickflip buff",S("AttackSpeedPerStack"))+(state.Available?R("Current kickflip buffs",state.Stacks):"")+Current("kickflip attack speed",state.Stacks*S("AttackSpeedPerStack")*100)+Current("kickflip movement speed",state.Stacks*(f("moveSpeedBonus")+f("moveSpeedBonusPerStack")*(q.Total-1))*100);
                case "ShackledLamp": return R("Skill uses per shot",H("UsesPerShot"))+R("Lamp-kill follow-up chance",Math.Min(90,K("Chance","ChancePerStack")),"% before luck")+R("Follow-up target range",40," m");
                default: return "";
            }
        }
        internal static string Equipment(string id,int tier,Func<string,double> f)
        {
            if(tier<1||tier>4)return "";
            var q=new QCounts().Add(tier,1);
            double H(string k)=>Value(id,k,q);
            string R(string label,double n,string unit="")=>Display.Row(label,n,unit);
            string Note(string text)=>Display.Stack(text)+"\n";
            switch(id)
            {
                case "BackThruster": return R("Thrust duration",H("Duration"),"s")+R("Ram damage",100*H("RamDamage"),"% base")+R("Ram interval",.75,"s")+R("Ram proc coefficient",1)+Note("Rams at 60%+ of the thrust cap; radius = body radius + 3 m.")+(tier==4?Note("Rams stun for 1s."):"");
                case "CloakingHeadband": return R("First-strike damage multiplier",1+H("Bonus"),"× before critical damage")+Note(tier==4?"Guaranteed crits and damage bonus for 1s after the first hit.":"The first hit after activation is a guaranteed critical hit.");
                case "GreaterWarbanner": return R("Banner radius multiplier",1+H("Radius"),"×")+R("Maximum banners",Math.Max(f("maxGreaterBanners"),H("MaxBanners")));
                case "Magnet": return R("Normal-item upgrade roll",H("UpgradeChance"),"%")+Note("One attempt per world pickup; upgrades to the Magnet's quality.");
                case "MIDAS": return R("Health sacrificed",100*H("HealthCost"),"% current HP")+R("Player gold payout multiplier",H("GoldMultiplier"),"×")+Note("Multiplier applies to the base payout at this reduced health cost; integer rounding applies.");
                case "WhiteFlag": return R("Flag radius",f("flagRadius")*(1+H("Radius"))," m")+R("Ally healing per second",100*H("Regen"),"% max HP")+R("Flag duration",tier==4?25:f("flagDuration"),"s")+(tier==4?Note("Only enemies are silenced."):"");
                default:return "";
            }
        }
    }
}
