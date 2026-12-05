using System;
using System.Collections.Generic;
namespace LookingGlassExtensions
{
    internal static class ClassicItemRules
    {
        internal static readonly HashSet<string> Ids=new HashSet<string>(StringComparer.Ordinal){"ArcaneBlades","BitterRoot","FireShield","LifeSavings","MuConstruct","MysteriousVial","RazorPenny","SnakeEyes","WeakenOnContact","ArmsRace","BearArmor","BoxingGloves","ElitesDropItems","EnergyCell","GoldenGun","GuardiansHeart","Jewel","MortarTube","PrisonShackles","RoyalMedallion","RustyJetpack","SmartShopper","HitList","HyperThreader","Permafrost","Thallium","USB","WickedRing","DroneRepairKit","LostDoll","Prescriptions","ResetSkillCooldown","Thqwibs"};
        internal static bool Supports(string id)=>Ids.Contains(id);
        internal static string Render(string id,int n,Func<string,double> f,ContentState s)
        {
            double L(string a,string b)=>AdditionalItemRules.Linear(n,f(a),f(b));
            string R(string label,double v,string units="")=>Display.Row(label,v,units);
            string P(string label,double v)=>R(label,v*100,"%");
            string N(string text)=>AdditionalItemRules.Note(text);
            string C(string label,double v,string unit="%")=>s.Available?R("Current "+label,v,unit):"";
            switch(id)
            {
                case "ArcaneBlades":return P("Movement speed after Teleporter activation",f("speedIncrease")*n);
                case "BitterRoot":return f("useAlternateVersion")!=0?R("Regeneration per kill buff at this level",f("alt_regenIncrease")*(1+.2*(s.Level-1))," HP/s")+R("Kill-buff duration",L("alt_duration","alt_durationStack"),"s")+C("kill-buff regeneration",s.Count("BitterRootBuff")*f("alt_regenIncrease")*(1+.2*(s.Level-1))," HP/s"):P("Maximum health bonus",L("maxHealthMultiplier","maxHealthMultiplierStack"));
                case "FireShield":return P("Blast damage",f("explosionDamageCoefficient"))+P("Burn total damage",f("igniteDamageCoefficient")*n)+R("Radius",f("blastRadius")," m")+R("Blast proc coefficient",1)+N("Triggers on a hit of at least 4.9% combined maximum health, shield loss, or leaving out-of-danger.");
                case "LifeSavings":return R("Gold per payout",L("gold","goldStack"))+R("Payout interval",f("intervalSeconds"),"s")+N("Native difficulty and scene restrictions apply.");
                case "MuConstruct":return P("Healing per pulse",f("ClassicItemsReturns.Items.Common.MuConstructBehavior::healAmount"))+R("Pulse interval",5/Math.Max(1,1+f("ClassicItemsReturns.Items.Common.MuConstructBehavior::cooldownReduction")*(n-1)),"s");
                case "MysteriousVial":return R("Regeneration at this level",L("regen","regenPerStack")*(1+.2*(s.Level-1))," HP/s");
                case "RazorPenny":return R("Critical chance",f("critChance")*n,"%")+R("Gold per critical hit",f("goldOnHit")*n);
                case "SnakeEyes":
                    int failures=0;for(int i=1;i<=6;i++)if(s.Count("Snake"+i)>0)failures=i;
                    return R("Crit per failed shrine roll",f("critChance"),"%")+P("Crit damage per failed roll",L("critDamageInitial","critDamageStack"))+C("shrine crit bonus",failures*f("critChance"))+C("shrine crit damage bonus",100*failures*L("critDamageInitial","critDamageStack"));
                case "WeakenOnContact":return R("Contact debuff duration",L("duration","durationPerStack"),"s")+P("Damage against weakened targets",.2)+N("The active hook uses a fixed 20% bonus; the damageBonus field is not used by it.");
                case "ArmsRace":return R("Drone missiles per volley",L("missileCount","missileCountPerStack"))+P("Missile damage",f("damageCoeff"))+R("Volley cooldown",f("cooldown"),"s");
                case "BearArmor":return R("Armor",L("armor","armorPerStack"));
                case "BoxingGloves":return R("Knockback roll",Math.Min(100,L("chance","chanceStack")),"% × attack proc")+R("Base knockback force",f("baseForce"))+R("Proc coefficient",0);
                case "ElitesDropItems":return R("Item drop roll on elite kill",Math.Min(100,4.5+1.5*(n-1)),"%");
                case "EnergyCell":
                    double extra=Math.Floor(.3*n*AdditionalItemRules.Clamp(1-(s.HealthFraction-.25)/.75,0,1)*100)/100;
                    return P("Attack speed at full health",.1*n)+P("Attack speed at 25% health or below",.4*n)+C("attack speed bonus",100*(.1*n+extra));
                case "GoldenGun":return R("Maximum damage buffs",L("buffCount","buffCountPerStack"))+C("Golden Gun damage bonus",s.Count("GoldenGunBuff"))+N("One buff gives +1% damage; required gold is difficulty-scaled by the native behavior.");
                case "GuardiansHeart":return P("Shield",f("shield")*n)+R("Extra shield-break armor",f("armor")*n)+N("Shield-gating behavior follows the native configuration.");
                case "Jewel":return P("Barrier per chest opening",L("barrierInitial","barrierStack"))+R("Base gold per chest",f("moneyToGrant"));
                case "MortarTube":return R("Mortar roll",f("procChance"),"% × attack proc")+P("Mortar damage",L("damageCoeff","stackDamageCoeff"))+R("Blast radius",f("blastRadius")," m")+R("Proc coefficient",f("procCoeff"));
                case "PrisonShackles":return P("Target attack-speed reduction",f("attackSpeedSlowMultiplier"))+R("Debuff duration",L("duration","durationStack"),"s × attack proc");
                case "RoyalMedallion":return R("Medallion proc chance",f("procChance"),"%")+R("Buff duration",L("buffDuration","buffDurationStack"),"s")+R("Maximum buff stacks",f("maxBuffStacks"))+N("Each buff: +6% attack speed, +3% damage and level-scaled regeneration; active buff also grants 10% movement speed.");
                case "RustyJetpack":return P("Jump-power bonus",.25*n)+N("Airhop follows the native Enable Airhop option.");
                case "SmartShopper":return P("Kill-gold bonus",L("moneyMult","moneyMultStack"))+N("Reward is rounded down after multiplication.");
                case "HitList":return R("Damage per earned mark",f("damagePerStack")," flat")+C("earned flat damage",s.Count("HitListPlayerBuff")*f("damagePerStack")," flat");
                case "HyperThreader":return P("Chain damage",f("damageCoeff"))+R("Additional bounces",L("bounceCount","bounceCountPerStack"))+R("Chain range",f("bounceRange")," m")+R("Proc coefficient",0);
                case "Permafrost":return R("Freeze roll",Math.Min(100,f("procChancePercentage")*n),"% before luck")+R("Freeze duration",2,"s × attack proc");
                case "Thallium":return R("Proc chance",f("chance"),"%")+R("Poison duration",L("duration","durationPerStack"),"s")+R("Damage multiplier from victim attack damage",f("enemyAttackDamageCoef"),"×")+P("Victim movement-speed reduction",f("enemyMoveSpeedCoef")/(1+f("enemyMoveSpeedCoef")));
                case "USB":return P("Atlas Cannon maximum-health damage",1-.6*Math.Pow(.8,n-1));
                case "WickedRing":return R("Bonus critical chance",f("bonusCrit"),"%")+R("All-skill cooldown refund on crit",L("cdr","cdrStack"),"s × attack proc");
                case "DroneRepairKit":return R("Drone buff duration",f("buffDuration"),"s")+P("Drone attack speed bonus",f("buffAttackSpeed"))+P("Drone cooldown reduction",f("buffCDReduction"))+R("Drone armor",f("buffArmor"));
                case "LostDoll":return P("Sacrificed health",f("selfHurtCoefficient"))+R("Orb damage",f("healthCoefficient")*100,"% combined max HP")+R("Proc coefficient",1);
                case "Prescriptions":return R("Duration",f("buffDuration"),"s")+P("Damage bonus",f("buffDamageMultiplier"))+P("Attack-speed bonus",f("buffAttackSpeed"));
                case "ResetSkillCooldown":return N("Applies an ammo pack to eligible skills; no extra charge is granted by viewing this tooltip.");
                case "Thqwibs":return R("Projectiles",f("projectileCount"))+P("Damage per projectile",f("damageCoefficient"));
                default:return "";
            }
        }
    }
}
