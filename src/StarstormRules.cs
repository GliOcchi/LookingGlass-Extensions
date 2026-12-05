using System;

namespace LookingGlassExtensions
{
    internal static class StarstormRules
    {
        internal static double InverseHyperbolic(double first,double extra,double cap,int count) => first+(cap-first)*(1-1/(1+extra*(count-1)));
        internal static string Render(string id,int n,Func<string,double> f,Func<string,int> item,Func<string,int> buff,int gadgetMode,bool reactorArmor,bool voidAllowed,bool player,Func<string,int> team=null,double level=1)
        {
            double L(string b,string s)=>f(b)+f(s)*(n-1);
            string R(string label,double value,string units="",string color="cIsUtility")=>Display.Row(label,value,units,color);
            string P(string label,double value,string suffix="%")=>R(label,value*100,suffix);
            int T(string name)=>team==null?n:team(name);
            switch(id)
            {
                case "ArmedBackpack": return P("Missile damage",f("backpackDamageCoeff")*n,"% base")+R("Minimum trigger chance",f("procMinimum"),"% before luck")+R("Roll per 1% base health lost",f("procMult"),"%");
                case "Fork": return R("Damage bonus",f("percentDamageBonus")*n,"%","cIsDamage");
                case "GuardingAmulet": return P("Conditional damage reduction",1-1/(1+f("damageReduction")*n));
                case "DormantFungus": return P("Healing per trigger",L("baseHealPercentage","stackHealPercentage"),"% max HP");
                case "ChucklingFungus": return P("Healing per second",L("baseHealFractionPerSecond","healFractionPerSecondPerStack"),"% max HP / s");
                case "CoffeeBag":
                    double cap=f("maxStax")*n;
                    return P("Bean drop chance",f("procChance"),"% × attack proc")+R("Maximum bean buffs",cap)+P("Attack speed at maximum buffs",f("atkSpeedBonus")*cap)+P("Movement speed at maximum buffs",f("moveSpeedBonus")*cap)+R("Buff duration",f("buffDuration"),"s");
                case "Diary": return R("Bonus levels",f("extraLevels"))+Display.Stack("Additional copies do not add more levels.");
                case "Needles": return R("Critical chance bonus",f("critChancePerStack")*n,"%","cIsDamage")+R("Needle strike chance on critical hit",f("needleStrikeChance"),"% × attack proc")+R("Needles per trigger",f("needleStrikeCount"))+P("Damage per needle",f("needleDamageCoefficient")*n,"% triggering damage")+R("Needle proc coefficient",f("needleProcCoefficient"));
                case "Malice": return P("Damage transferred",f("damageCoeff"),"% of triggering damage")+R("Targets",f("bounceStack")*n)+R("Range",L("radiusBase","radiusPerStack")," m")+R("Proc Coefficient",f("procCo"));
                case "MoltenCoin": return R("Trigger chance",f("procChance"),"% × attack proc")+P("Burn coefficient",f("damageCoeff"),"% triggering damage")+R("Gold gained (before difficulty scaling)",f("coinGain"));
                case "UniversalCharger": return R("Recharge interval",f("baseCooldown")/(1+f("cooldownReductionPerStack")*(n-1)/100),"s");
                case "UraniumHorseshoe": return P("Movement speed bonus",f("movespeed")*n)+P("Jump bonus",f("jumpBoost")*n);
                case "BabyToys": return R("Level reduction",f("levelReductionPerStack")*n);
                case "BlastKnuckles": return P("Blast damage",L("damageCoefficient","damageCoefficientPerStack"),"% base")+R("Proc Coefficient",f("procCoefficient"))+R("Maximum charges",f("maxCharges"))+R("Charge cooldown",f("cooldownPerCharge"),"s")+R("Range",f("range")," m");
                case "CrypticSource": return P("Burst damage",f("damageCoefficient")*n,"% base")+R("Radius",L("baseRadius","stackRadius")," m")+R("Proc Coefficient",f("procCoefficient"))+R("Sprint distance required",f("minimumSprintDistance")," m");
                case "HuntersSigil": return R("Armor while in the sigil",L("baseArmor","stackArmor"))+P("Damage bonus while in the sigil",L("baseDamage","stackDamage"))+R("Sigil radius",f("radius")," m");
                case "JetBoots": return P("Jump blast damage",L("baseDamage","stackDamage"),"% base")+R("Blast radius",L("baseRadius","stackRadius")," m")+R("Jump cooldown",f("jumpCooldown"),"s");
                case "LightningOnKill": return P("Lightning damage",f("damageCoeff"),"% base")+R("Targets",L("bounceBase","bounceStack"))+R("Range",L("radiusBase","radiusPerStack")," m")+R("Proc Coefficient",f("procCo"));
                case "PoisonousGland": return R("Debuff duration per application",2*n,"s")+R("Miss chance per debuff (hyperbolic)",100*(1-1/(1+f("missChance")/100)),"%")+Display.Stack("Miss chance scales with active debuffs on the target, not item copies.");
                case "StrangeCan": return R("Intoxicate chance",L("procChance","procChancePerStack"),"% × attack proc")+P("Damage per Intoxicate stack",f("damageCoefficient"),"% base / s")+R("Healing per Intoxicate stack on kill",L("healAmount","healAmountPerStack")," HP")+R("Maximum Intoxicate stacks",f("maxStacks"))+R("Duration",f("buffDuration"),"s");
                case "WatchMetronome": return P("Maximum sprint movement speed",f("maxMovementSpeed"))+R("Maximum buff duration",L("maxDuration","maxDurationPerStack"),"s");
                case "DroidHead": return P("Security drone damage multiplier",f("baseDamage")*n)+R("Drone lifetime",L("baseLifeTime","stackLifeTime"),"s");
                case "Insecticide": return P("Infestation trigger chance",f("chance"),"% × attack proc")+P("Infestation damage coefficient",f("damageCoeff")*n,"% base")+R("Duration",f("duration"),"s");
                case "NkotasHeritage": return R("Items per level-up",f("itemsPerStack")*n);
                case "GreenChocolate": return P("Trigger health-loss threshold",f("damageThreshold"),"% max HP")+P("Damage reduction",f("damageReduction"))+P("Damage bonus while active",f("buffDamage"))+R("Critical chance while active",f("buffCrit"),"%")+R("Buff duration",L("baseDuration","stackDuration"),"s");
                case "SwiftSkateboard":
                    double max=f("maxStacks")+f("maxStacksPerStack")*(n-1);
                    return R("Maximum push buffs",max)+P("Movement speed per push",L("moveSpeedBonus","moveSpeedBonusPerStack"))+P("Movement speed at maximum pushes",L("moveSpeedBonus","moveSpeedBonusPerStack")*max)+R("Push duration",f("buffDuration"),"s");
                case "PortableReactor": return R("Stage-start duration",(player?f("invulnTime"):f("invulnTime")/4)+f("stackingInvuln")*(n-1),"s")+P("Movement speed while active",1)+
                    (reactorArmor?R("Armor while active",100)+Display.Stack("StarstormSquared: replaces invulnerability."):Display.Healing("Invulnerable while active (except Void Death)."));
                case "ErraticGadget":
                    string modeText;
                    if(gadgetMode==2) modeText=R("Lightning damage multiplier",3+1.5*(n-1),"×","cIsDamage")+Display.Stack("StarstormSquared: on-hit lightning removed.\n");
                    else modeText=P("On-hit lightning chance",f("procChance"),"% × attack proc")+P("Lightning proc damage",f("damageCoefficient"),"% base")+R("Lightning targets",1+f("bounceTargets")+2*(n-1))+ (gadgetMode==1?R("Lightning damage multiplier",2,"×","cIsDamage"):R("Repeated lightning damage multiplier",f("repeatDamageMultiplier"),"×","cIsDamage"));
                    return modeText+(gadgetMode>0?"\n"+Display.Stack("Supported lightning proc coefficients use the same multiplier; Royal Capacitor is damage-only."):"")+"\nVoid lightning: "+(voidAllowed?Display.Utility("affected (Squared setting)"):Display.Stack("unaffected"));
                case "RelicOfMass": return P("Additional base health",f("healthIncrease")*n)+R("Acceleration multiplier",1/(f("acclMult")*n),"×");
                case "RelicOfTermination": return R("Time to kill the marked enemy",f("maxTime")*Math.Pow(1-f("timeReduction"),n-1),"s");
                case "RelicOfDuality": return R("Effect duration",4*n,"s × triggering proc coefficient");
                case "ScavengersFortune": return R("Wealth buff duration",30*n,"s")+P("Health while wealthy",.5)+P("Damage while wealthy",.5);
                case "ShackledLamp": return P("Soul damage",2+n,"% base");
                case "DebuffMissiles": return R("Missile chance per target debuff",f("percentChancePerDebuff")+n-1,"%")+P("Missile damage",4,"% triggering damage");
                case "EliteDamageBonus": return R("Elite reward chance",20+10*n,"% before luck");
                case "HitList": return R("Permanent damage bonus earned",item("StackHitList"),"%","cIsDamage");
                case "MaxHpOnKill": return R("Permanent health earned",item("StackMaxHpOnKill")," HP");
                case "ShieldGate": return R("Permanent shield earned",item("StackShieldGate")," shield");
                case "SnakeEyes": return R("Critical chance earned",item("StackSnakeEyes"),"%","cIsDamage");
                case "StirringSoul": return R("Initial soul roll",f("initChance")*200,"%")+R("Roll increase after failure",f("initChance")*200,"%")+R("Soul roll cap",f("maxChance")*200,"%");
                case "Bleedout": return R("Additional copied bleed applications",n-1);
                case "ItemOnBossKill": { int total=T(id); return R("Team copies",total)+R("Boss reward roll (current code)",Math.Max(0,Math.Min(100,1-Math.Pow(.97,total)*100)),"%"); }
                case "ItemOnEliteKill": { int total=T(id); return R("Team copies",total)+R("Elite reward roll",Math.Min(100,6+2*(total-1)),"% before luck"); }
                case "ScrapFromChest": { int total=T(id); return R("Team copies",total)+R("Extra scrap chance",Math.Min(100,33+11*(total-1)),"% before luck"); }
                case "FieldAccelerator": { int total=T(id); return R("Team copies",total)+P("Teleporter radius increase",f("radiusPerStack")*total)+P("Charge per kill",f("chargePerKill")); }
                case "PrimalBirthright": return R("Birthright chests",n)+R("Claim time",L("birthrightCompletionTime","birthrightCompletionTimeStacking"),"s");
                case "RelicOfForce":
                    double penalty=InverseHyperbolic(f("forcePenalty"),f("forcePenalty"),.9,n);
                    return P("Attack speed reduction",penalty)+P("Secondary / utility / special cooldown increase",penalty)+R("Extra delayed hits",n)+R("Hit delay",f("hitDelay"),"s");
                case "RelicOfEchelon": return P("Equipment cooldown growth per use",Math.Pow(1+f("cooldownIncrease"),n)-1)+R("Health during equipment buff",f("healthBonus")*(n-1)," HP")+R("Damage during equipment buff",f("damageBonus")*(n-1)," flat")+R("Buff duration",f("buffDuration"),"s");
                case "BloodTester": return R("Healing per buff trigger",f("healthRegen")," HP + "+Display.N(f("percentHealthRegen"))+"% max HP")+R("Healing duration",f("buffDuration"),"s")+R("Gold threshold",f("goldRequirement"));
                case "DetritiveTrematode": return P("Target health threshold",1-(1-f("missingHealthPercentage"))*Math.Pow(1-f("missingHealthPercentagePerStack"),n-1))+P("DoT multiplier",f("trematodeDamage")*n);
                case "IceTool": return R("Additional wall jumps",n);
                case "X4":
                    double regen=L("baseRegenBoost","stackRegenBoost");
                    return P("Secondary cooldown reduction",1-Math.Pow(1-f("cdReduction"),n))+R("Regeneration per active buff at this level",regen*(1+level/5)," HP/s")+R("Regen buff duration",f("regenDuration"),"s");
                case "LowQualitySpeakers": return R("Blast / projectile-clear radius",f("baseRadius")+n*(f("radiusPerStack")-1)," m")+P("Trigger chance at full health",f("baseProcChance"))+P("Trigger chance near zero health",f("maxProcChance"))+R("Trigger cooldown",f("cooldown"),"s");
                case "RainbowRoot": return P("Branch health",f("branchHealth"),"% owner HP")+R("Maximum hits per branch",f("maxHits"))+R("Branch interval",20/InverseHyperbolic(1,.5,10,n),"s");
                case "StickyOverloader": return R("Initial application chance",f("procChance"),"% × attack proc")+R("Maximum charges",L("maxStacks","maxStacksPerStack"))+R("Charge duration",f("buffDuration"),"s");
                case "BaneFlask": return R("Bane DoT damage multiplier",n,"×")+R("Duration",f("debuffDuration"),"s")+R("Debuff spread radius",f("aoeRange")," m");
                case "GalvanicCore":
                    double chance=L("stunChance","stunChanceStacking");
                    return P("Stun chance",chance/(1+chance),"% × attack proc")+P("Enemy maximum-health reduction",f("healthPenalty"))+R("Aura radius",L("baseAuraRadius","scalingAuraRadius")," m");
                case "ToySoldiers": return P("Summon damage bonus",(f("stackDamage")+Math.Max(f("baseDamage")-10,0))*n/10)+P("Summon health bonus",(f("stackHealth")+Math.Max(f("baseHealth")-10,0))*n/10);
                case "RelicOfExtinction": return R("Orb radius",L("baseRange","scalingRange")," m");
                case "ShardGold": case "ShardScav": case "ShardStorm": case "ShardVoid": return Display.Stack("Crafting / progression resource. No passive stat bonus per copy.");
                case "ShellPiece": return Display.Stack("Progression item; consumed pieces return at the next stage.");
                case "Remuneration": return Display.Stack("Stage reward mechanic; additional copies do not grant a passive stat bonus.");
                default: return null;
            }
        }
    }
}


