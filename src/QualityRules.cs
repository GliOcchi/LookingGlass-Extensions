using System;
using System.Collections.Generic;
using System.Text;

namespace LookingGlassExtensions
{
    // Weights are implementation coefficients from Quality 0.8.5, not parsed tooltip numbers.
    // Conditional effects are potential values at the trigger described by the original item text.
    internal static class QualityRules
    {
        private sealed class Rule
        {
            internal string Label, Unit;
            internal double U, R, E, L, Scale;
            internal Rule(string label, string unit, double u, double r, double e, double l, double scale)
            { Label=label; Unit=unit; U=u; R=r; E=e; L=l; Scale=scale; }
        }
        private static readonly Dictionary<string,List<Rule>> rules = new Dictionary<string,List<Rule>>(StringComparer.Ordinal);
        private static void A(string id, string label, string unit, double u, double r, double e, double l, double scale=1)
        {
            if (!rules.TryGetValue(id,out var list)) rules.Add(id,list=new List<Rule>());
            list.Add(new Rule(label,unit,u,r,e,l,scale));
        }
        static QualityRules()
        {
            A("AlienHead","Cooldown refund roll per kill","%",15,35,75,100);
            A("ArmorPlate","Armor buff duration after 15 hits","s",3,6,9,12);
            A("ArmorReductionOnHit","Additional damage coefficient","% base",5,9,15,20,100);
            A("AttackSpeedAndMoveSpeed","Bonus to the lower speed stat","%",.1,.2,.4,.6,100);
            A("AttackSpeedOnCrit","Extra attack speed per quality buff","%",.01,.02,.03,.05,100);
            A("AttackSpeedOnCrit","Maximum quality buffs","",40,45,60,75);
            A("Bandolier","Extra skill restocks","",3,6,10,15);
            A("BarrierOnCooldown","Extra barrier multiplier","%",.3,.6,1,1.5,100);
            A("BarrierOnCooldown","Barrier per second of cooldown","% max HP",.01,.02,.03,.04,100);
            A("BarrierOnOverHeal","Armor while barrier is active","",20,50,80,100);
            A("Bear","Invulnerability per 1% blocked damage","s",.02,.05,.1,.15);
            A("Bear","Maximum block invulnerability","s",3,6,9,12);
            A("BeetleGland","Extra beetle attack repeats","",1,3,6,10);
            A("Behemoth","Explosion proc coefficient","",.1,.3,.7,.9);
            A("BleedOnHit","Bleed damage bonus","%",.1,.2,.3,.5,100);
            A("BleedOnHitVoid","Collapse damage bonus","%",.1,.2,.3,.5,100);
            A("BonusGoldPackOnKill","Maximum quality gold buffs","",20,40,60,100);
            A("BossDamageBonus","Damage coefficient per boss-mark tick","%",.01,.015,.0125,.02,100);
            A("BossDamageBonus","Additional mark duration","s",5,10,15,20);
            A("BounceNearby","Pull duration","s",1,2,4,6);
            A("ChainLightning","Additional arc count","",3,5,8,12);
            A("ChainLightningVoid","Additional lightning proc coefficient","",.1,.3,.5,.8);
            A("CloverVoid","Quality upgrade chance","%",.1,.25,.35,.5,100);
            A("CritAtLowerElevation","Knockdown roll chance","%",10,20,35,50);
            A("CritDamage","Extra critical tier roll","%",20,35,50,75);
            A("CritGlasses","Critical damage bonus","%",.15,.3,.8,1.2,100);
            A("CritGlassesVoid","Execution search radius"," m",15,25,35,50);
            A("Crowbar","Charged-hit bonus damage","% base",.5,1,2.5,4,100);
            A("Dagger","Additional daggers","",2,5,8,10);
            
            A("DroneWeapons","Elite-drone roll chance","%",10,25,50,75);
            A("Duplicator","Item sharing roll chance","%",15,30,50,80);
            A("ElementalRingVoid","Additional black-hole damage coefficient","% base",3,4,5,6,100);
            
            A("ExplodeOnDeath","Additional blast radius"," m",.25,.5,1,2);
            A("ExplodeOnDeathVoid","Additional flame damage coefficient","% base",.5,.7,1,1.5,100);
            A("ExtraStatsOnLevelUp","Level bonus if consumed","",1,2,3,5);
            A("ExtraStatsOnLevelUp","Ambient level penalty if consumed","",2,4,6,8);
            A("FallBoots","Additional minimum impact damage","% base",1,2,3,5,100);
            A("FallBoots","Additional maximum impact damage","% base",10,20,30,50,100);
            A("FireballsOnHit","Additional fireballs","",2,4,6,8);
            A("FireRing","Tornado lifetime bonus","%",.05,.15,.3,.5,100);
            A("FireRing","Tornado scale bonus","%",.5,.75,1,2,100);
            A("Firework","Firework scale bonus","%",1,2,3,5,100);
            A("Firework","Additional firework damage coefficient","% base",1,1.5,2.5,3,100);
            A("FlatHealth","Health reward per objective"," HP",40,80,130,200);
            A("FragileDamageBonus","Additional damage while active","%",.1,.2,.4,.6,100);
            A("FreeChest","Additional chest roll","%",50,75,100,150);
            A("GhostOnKill","Additional ghost spawn chance","%",10,20,30,40);
            A("GoldOnHurt","Bonus gold per trigger (before difficulty scaling)","",25,50,75,100);
            A("HeadHunter","Additional damage per elite buff","%",.2,.4,.8,1,100);
            A("HealingPotion","Chemical burn total damage coefficient","% base",2.5,6,10,16,100);
            A("HealOnCrit","Scythe damage coefficient","% base",6,9,12,15,100);
            A("HealWhileSafe","Temporary health per kill while safe"," HP",2,4,8,12);
            A("IceRing","Additional freeze threshold reduction","%",.05,.1,.2,.4,100);
            A("Icicle","Frost roll chance","%",20,30,50,75);
            A("Icicle","Aura radius bonus","%",.3,.5,.8,1,100);
            A("IgniteOnKill","Quality aura damage per tick","% base",1,2,3,5,100);
            A("ImmuneToDebuff","Debuff spread radius"," m",25,50,75,100);
            A("IncreaseHealing","Invulnerability coefficient","",2,4,6,8);
            A("IncreasePrimaryDamage","Quality zone damage coefficient bonus","% base",8,12,14,16,100);
            A("Infusion","Quality health reward on kill"," HP",10,20,35,55);
            A("ItemDropChanceOnKill","Quality tier-weight bonus","",1,2,4,8);
            A("JumpBoost","Additional vertical velocity per jump","%",.2,.4,.7,1,100);
            A("JumpDamageStrike","Damage per movement-speed coefficient","% base",1.5,2.5,3.5,5,100);
            A("KillEliteFrenzy","Additional damage per frenzy buff","%",.1,.2,.4,.6,100);
            A("KnockBackHitEnemies","Additional collision damage coefficient","% base",.05,.1,.2,.35,100);
            A("Knurl","Quality proc damage coefficient","% base",4,5,6,8,100);
            A("LaserTurbine","Additional explosion radius"," m",4,7,10,14);
            A("LaserTurbine","Additional charge duration per kill","s",1,3,5,7);
            A("LightningStrikeOnHit","Additional lightning damage coefficient","% base",8,12,16,25,100);
            A("Medkit","Healing radius"," m",7,15,25,40);
            A("MeteorAttackOnHighDamage","Meteor radius bonus","%",.75,1,1.5,2,100);
            A("MinorConstructOnKill","Maximum construct search radius"," m",30,60,100,300);
            A("Missile","Large missile roll chance","%",10,15,25,40);
            A("Missile","Additional large missile damage coefficient","% base",1.5,3,6,8,100);
            A("MissileVoid","Maximum quality missile damage coefficient","% base",1,2,3,5,100);
            A("MoreMissile","Additional missile roll","%",50,100,150,250);
            A("MoveSpeedOnKill","Movement speed per quality buff","%",.005,.006,.007,.01,100);
            A("MoveSpeedOnKill","Maximum quality buffs","",100,150,200,250);
            
            A("MushroomVoid","Additional flat healing coefficient","% max HP",.01,.03,.05,.1,100);
            A("NearbyDamageBonus","Additional close-range damage","%",.1,.2,.35,.5,100);
            A("NovaOnHeal","Nova damage bonus","%",1,2,3,4,100);
            A("NovaOnLowHealth","Mini-nova damage coefficient","% base",7,15,30,60,100);
            A("OutOfCombatArmor","Stun duration","s",2,4,6,8);
            A("ParentEgg","Overheat buff duration","s",1,1.5,2,2.5);
            A("ParentEgg","Sun range"," m",20,30,40,50);
            A("PermanentDebuffOnHit","Quality hit damage coefficient","% base",.5,1,1.5,2,100);
            A("PersonalShield","Maximum additional shield","% max HP",.2,.5,.9,2,100);
            A("Phasing","Stealth roll chance","%",5,15,30,60);
            A("Plant","Healing rate bonus","%",.15,.3,.6,1,100);
            A("PrimarySkillShuriken","Reload-time reduction","s",.1,.3,.5,1);
            A("Seed","Healing as a fraction of damage dealt","%",.01,.03,.06,.1,100);
            A("SharedSuffering","Quality orb search radius"," m",25,35,50,65);
            A("ShieldBooster","Maximum radius increase"," m",5,12,18,25);
            A("ShieldBooster","Maximum damage coefficient increase","% base",2,5,10,15,100);
            A("SiphonOnLowHealth","Siphon explosion damage coefficient","% base",8,10,12,15,100);
            A("SlowOnHit","Quality slow roll chance","%",10,20,35,60);
            A("SlowOnHitVoid","Root radius"," m",4,7,10,15);
            A("SpeedBoostPickup","Invisibility duration","s",1,3,6,8);
            A("SprintOutOfCombat","Additional out-of-combat movement speed","%",.2,.4,.7,1,100);
            A("SprintWisp","Explosion radius"," m",7,15,25,40);
            A("SprintWisp","Additional explosion damage coefficient","% base",4,6,8,10,100);
            A("Squid","Summoned turret damage-boost item count","",3,4,5,6);
            A("StickyBomb","Blast scale bonus","%",.2,.5,1,2,100);
            A("StickyBomb","Additional bomb damage coefficient","% base",.5,.8,1.2,2,100);
            A("StrengthenBurn","Additional burn coefficient","%",.1,.2,.3,.5,100);
            A("StunAndPierce","Bounce roll chance","%",75,150,300,500);
            A("StunChanceOnHit","Quality stun coefficient","",.15,.3,.45,.6);
            A("Talisman","Temporary equipment charges","",1,2,3,4);
            A("Talisman","Additional cooldown refund fraction","%",.05,.1,.2,.33,100);
            A("Thorns","Additional retaliation damage coefficient","% base",1,2,3,5,100);
            A("Tooth","Primary buff duration","s",1,2,3,5);
            A("Tooth","Secondary buff duration","s",2,4,6,10);
            A("Tooth","Barrier on pickup"," HP",15,25,35,50);
            A("Tooth","Cooldown reduction on pickup","s",1,2,3,5);
            A("TPHealingNova","Healing nova rate bonus","%",.4,.8,1.2,1.6,100);
            A("VoidMegaCrabItem","Additional spawn rate","",.1,.3,.5,1);
            A("VoidMegaCrabItem","Summon damage-boost item count","",3,5,7,10);
            A("WarCryOnMultiKill","Additional damage per quality buff","%",.01,.02,.03,.05,100);
            A("WardOnLevel","Maximum quality buffs","",30,40,50,60);
            A("WardOnLevel","Warbanner duration","s",10,20,30,40);
            A("Clover","Personal quality-roll luck","",1,2,3,5);
            A("TriggerEnemyDebuffs","Debuff duration bonus","%",.2,.5,.75,1.5,100);
            A("IncreaseDamageOnMultiKill","Additional buff duration","s",1,3,5,7);
            A("EquipmentMagazineVoid","Void damage bonus","%",.1,.2,.4,.5,100);
            A("ShinyPearl","Maximum extra luck","",100,200,400,600,.01);
            A("ShockDamageAura","Temporary copies per selected item","",2,3,4,5);
        }
        internal static string Render(string id, QCounts q, double level=1,double bonusHealth=0)
        {
            if (q.QualityTotal <= 0) return "";
            var output = new StringBuilder();
            if (rules.TryGetValue(id,out var list))
                foreach (var rule in list)
                {
                    double value=q.Sum(rule.U,rule.R,rule.E,rule.L)*rule.Scale;
                    if(id=="CloverVoid") value=Math.Min(100,value);
                    output.Append(Display.Row(rule.Label,value,rule.Unit));
                }
            switch(id)
            {
                case "AttackSpeedAndMoveSpeed":
                    output.Append("Attack speed <style=cIsUtility>or</style> movement speed; <style=cIsUtility>only one at a time</style>.\n")
                        .Append(Display.Stack("Compares each stat relative to its base value, excluding sprint. Ties favor movement speed."));
                    break;
                case "Hoof": output.Append(Display.Row("Movement speed (family total)",(.14*q.B+q.Sum(.25,.4,.6,.75))*100,"%")); break;
                case "Syringe": output.Append(Display.Row("Attack speed (family total)",(.15*q.B+q.Sum(.3,.6,1.05,1.5))*100,"%")); break;
                case "SprintBonus": output.Append(Display.Row("Sprint bonus (family total)",(.25*q.B+q.Sum(.4,.5,.65,.8))*100,"%")); break;
                case "BarrierOnKill": output.Append(Display.Row("Barrier decay reduction",(1-q.Product(.9,.8,.5,.25))*100,"%")); break;
                case "BoostAllStats": output.Append(Display.Row("Quality cooldown reduction",(1-q.Product(.7,.6,.5,.4))*100,"%")); break;
                case "FallBoots": output.Append(Display.Row("Impact-distance reduction",(1-q.Product(.9,.8,.7,.6))*100,"%")); break;
                case "SecondarySkillMagazine": output.Append(Display.Row("Free secondary restock chance",(1-q.Product(.85,.75,.6,.4))*100,"%")); break;
                case "UtilitySkillMagazine": output.Append(Display.Row("Remaining-cooldown reduction",(1-q.Product(.9,.8,.7,.5))*100,"%")); break;
                case "TeleportOnLowHealth": output.Append(Display.Row("Charge interval",10*q.Product(.9,.7,.5,.25),"s")); break;
                case "Feather": output.Append(Display.Row("Additional jumps (family total)",q.B+q.Sum(3,5,7,9))); break;
                case "DeathMark": output.Append(Display.Row("Soul-strike damage bonus",(0.5+Math.Max(0,bonusHealth)*.01*q.Sum(1,2,3,4))*100,"% triggering damage")); break;
                case "MushroomVoid": output.Append(Display.Row("Healing pack scale",Math.Pow(q.Sum(1,2,3,4),.25),"×")); break;
                case "EquipmentMagazine": output.Append(Display.Row("Free equipment restock chance",100*(1-1/(1+q.Sum(10,20,35,60)/100)),"% before luck")); break;
                case "PersonalShield": output.Append(Display.Row("Shield per interaction (highest tier)",q.Highest(.02,.05,.07,.1)*100,"% max HP")); break;
                case "IncreaseDamageOnMultiKill": output.Append(Display.Row("Maximum buffs lost on damage",q.Highest(10,5,3,1))); break;
                case "EquipmentMagazineVoid": output.Append(Display.Row("Special cooldown reduction (highest tier)",q.Highest(.1,.2,.4,.55)*100,"%")); break;
                case "ShockNearby": output.Append(Display.Row("Pulse interval reduction",(1-q.Product(.9,.8,.7,.5))*100,"%")); break;
                case "ConstructBubble": output.Append(Display.Row("Shield cooldown (highest tier)",q.Highest(8,4,2,1),"s")); break;
                case "ShinyPearl": output.Append(Display.Row("Luck gained per failed roll",q.Highest(1,2,4,6)*.01)).Append(Display.Row("Luck buff duration",q.Highest(10,15,20,30),"s")); break;
                case "ShockDamageAura": output.Append(Display.Row("Recently acquired items selected",q.Highest(2,3,4,5))); break;
                case "DelayedDamage": output.Append(Display.Row("Debuff chance (highest tier)",q.Highest(10,15,20,25),"% before luck")).Append(Display.Row("Maximum quality debuffs",q.Total*3)); break;
                case "BearVoid": output.Append(Display.Row("Fog clouds on block",q.QualityTotal)).Append(Display.Row("Fog radius (highest tier)",q.Highest(15,25,40,60)," m")); break;
                case "ExtraLife": output.Append(Display.Row("Death-effect repeats on revival",q.Highest(12,18,25,30))); break;
                case "ExtraShrineItem": if(q.QualityTotal>0) output.Append(Display.Row("Team: shrine prices stop increasing after",q.Highest(2,1,1,1)," successful purchases")); break;
                case "AttackSpeedPerNearbyAllyOrEnemy":
                    double perBuff=NearbyAttackPerBuff(q);
                    double diameter=NearbyDiameterPerBuff(q);
                    output.Append(Display.Row("Attack speed per quality buff",perBuff*100,"%")).Append(Display.Row("Additional diameter per quality buff",diameter," m")); break;
                case "Pearl":
                    if(q.U>0) output.Append(Display.Row("Health (family total)",(.1*q.Total+.2*q.U)*100,"%")).Append(Display.Row("Extra regeneration at this level",q.U*(3+.6*(level-1))," HP/s"));
                    if(q.R>0) output.Append(Display.Row("Additional base shield",50," shield")).Append(Display.Row("Shield multiplier bonus",q.R*80,"%"));
                    if(q.E>0) output.Append(Display.Row("Positive armor multiplier bonus",q.E*50,"%"));
                    if(q.L>0) output.Append(Display.Row("Damage bonus",q.L*40,"%","cIsDamage"));
                    break;
            }
            return output.ToString();
        }
        internal static IEnumerable<string> CoveredIds => rules.Keys;
        internal static double NearbyAttackPerBuff(QCounts q)=>q.Highest(.05,.1,.2,.35)+Math.Max(0,q.U-1)*.025+Math.Max(0,q.R-1)*.05+Math.Max(0,q.E-1)*.1+Math.Max(0,q.L-1)*.15;
        internal static double NearbyDiameterPerBuff(QCounts q)=>q.Highest(5,10,20,40)+Math.Max(0,q.U-1)*2+Math.Max(0,q.R-1)*5+Math.Max(0,q.E-1)*10+Math.Max(0,q.L-1)*20;
    }
}



