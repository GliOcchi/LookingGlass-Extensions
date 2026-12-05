using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Bootstrap;
using LookingGlass.ItemStatsNameSpace;
using RoR2;

namespace LookingGlassExtensions
{
    internal sealed class More033Adapter
    {
        private readonly StarstormAdapter starstorm;
        private readonly Dictionary<ItemIndex,Entry> items=new Dictionary<ItemIndex,Entry>();
        private readonly Dictionary<EquipmentIndex,(string id,int tier,LiveObjectNumbers numbers)> equipment=new Dictionary<EquipmentIndex,(string,int,LiveObjectNumbers)>();
        private readonly Dictionary<string,BuffDef> buffs=new Dictionary<string,BuffDef>();
        private const BindingFlags All=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance;
        private static readonly HashSet<string> TeamScoped=new HashSet<string>{"CorpseLily","HexOfPatience","HexOfStrife","TotemOfAvarice"};
        private static readonly Dictionary<string,string> Hallowed=new Dictionary<string,string>{["BlightZone"]="CorpseLily",["LowHealthOrbSpawner"]="DreamCrucible",["LowHealthOrbSpawnerConsumed"]="DreamCrucible",["RechargeableJump"]="EarthboundVessel",["CausticPheromones"]="InfernalMark",["DreamDemon"]="NightmareDemon",["SprintDamage"]="RitualHelmet",["SanguineChalice"]="SanguineChalice",["GhostBlades"]="StainedScimitar",["GoldenGoose"]="TotemOfAvarice",["VengefulSpirit"]="VengefulSpirit",["VengefulSpiritRageMode"]="VengefulSpirit",["VileCenser"]="VileCenser",["SlipperyGround"]="HexOfAcceleration",["Blindness"]="HexOfBlindness",["LowerHealing"]="HexOfFamine",["ShareItemsWithEnemies"]="HexOfGreed",["HexHaunting"]="HexOfHaunting",["WeakAssHamstring"]="HexOfLeaping",["RoamingItemDisable"]="HexOfLoss",["Mimicry"]="HexOfMimicry",["RandomDebuffOnInteract"]="HexOfMisfortune",["BarrierEnemiesOnKill"]="HexOfOssification",["HexCurse"]="HexOfPain",["OutOfTPRadius"]="HexOfPatience",["IncreasedDifficulty"]="HexOfRain",["HexMountain"]="HexOfStrife"};
        internal More033Adapter(StarstormAdapter starstorm)
        {
            this.starstorm=starstorm;
            var more=Chainloader.PluginInfos[Plugin.MoreQuality].Instance.GetType().Assembly;
            var ss2=Chainloader.PluginInfos[Plugin.Starstorm].Instance.GetType().Assembly;
            var names=new Dictionary<ItemDef,(string name,bool dlc)>();
            void Names(Type type,bool dlc)
            {
                if(type==null)return;
                foreach(var field in type.GetFields(All))if(field.IsStatic&&field.FieldType==typeof(ItemDef)){var item=(ItemDef)field.GetValue(null);if(item)names[item]=(field.Name,dlc);}
            }
            Names(ss2.GetType("SS2.SS2Content+Items",true),false);
            Names(typeof(CharacterBody).Assembly.GetType("RoR2.DLC4Content+Items"),true);
            var registry=(IDictionary)more.GetType("MoreQuality.QualityContent",true).GetField("itemGroups",All).GetValue(null);
            string version = Chainloader.PluginInfos[Plugin.MoreQuality].Metadata.Version.ToString();
            int families=0;
            foreach(DictionaryEntry pair in registry)
            {
                var item=(ItemDef)pair.Key;if(!item||!names.TryGetValue(item,out var info))continue;
                string id=info.dlc?(Hallowed.TryGetValue(info.name,out var mapped)?mapped:null):info.name;if(id==null || More033Data.UsesNativeTooltip(version, id))continue;
                object group=pair.Value;var type=group.GetType();
                ItemIndex Read(string tier)=>(ItemIndex)type.GetProperty(tier+"ItemIndex",All).GetValue(group);
                var entry=new Entry{Id=id,Item=item,Dlc=info.dlc,Group=new QualityGroup(id,new[]{item.itemIndex,Read("Uncommon"),Read("Rare"),Read("Epic"),Read("Legendary")})};
                if(!info.dlc)entry.Numbers=new LiveObjectNumbers(ss2.GetType("SS2.Items."+StarstormAdapter.NumericType(id),true));
                string ns=info.dlc?"MoreQuality.Hallowed.":"MoreQuality.Items.";
                var owner=more.GetType(ns+id,false);
                if(owner!=null)
                {
                    foreach(string field in new[]{"blood","absorbed"})if(owner.GetField(field,All)?.GetValue(null) is IDictionary data)entry.Stored=data;
                }
                foreach(var index in entry.Group.Indices)if(index!=ItemIndex.None)items.Add(index,entry);
                families++;
            }
            var eqGroups=(IDictionary)more.GetType("MoreQuality.QualityContent",true).GetField("equipmentGroups",All).GetValue(null);
            foreach(DictionaryEntry pair in eqGroups)
            {
                var def=(EquipmentDef)pair.Key;string id=null;
                foreach(var field in ss2.GetType("SS2.SS2Content+Equipments",true).GetFields(All))if(field.FieldType==typeof(EquipmentDef)&&ReferenceEquals(field.GetValue(null),def)){id=field.Name;break;}
                if(id==null)continue;int tier=0;var type=pair.Value.GetType();
                foreach(string name in new[]{"Uncommon","Rare","Epic","Legendary"}){tier++;var index=(EquipmentIndex)type.GetProperty(name+"EquipmentIndex").GetValue(pair.Value);if(index!=EquipmentIndex.None)equipment.Add(index,(id,tier,new LiveObjectNumbers(ss2.GetType("SS2.Equipments."+id,true))));}
            }
            void Buffs(Type type)
            {
                if(type==null)return;
                foreach(var field in type.GetFields(All))if(field.IsStatic&&field.FieldType==typeof(BuffDef)){var b=field.GetValue(null) as BuffDef;if(b)buffs[field.Name]=b;}
            }
            Buffs(more.GetType("MoreQuality.CustomBuffs",true));Buffs(ss2.GetType("SS2.SS2Content+Buffs",true));Buffs(typeof(CharacterBody).Assembly.GetType("RoR2.DLC4Content+Buffs"));
            Plugin.LogInfo("MoreQuality "+Chainloader.PluginInfos[Plugin.MoreQuality].Metadata.Version+": "+families+" item families and "+equipment.Count+" equipment variant indices mapped, including Hallowed Concepts.");
        }
        internal bool TryDescribe(ItemDef item,int count,CharacterMaster master,bool next,string original,out string result)
        {
            result=null;if(!item||!master||!master.inventory||!items.TryGetValue(item.itemIndex,out var entry))return false;
            if(ItemDefinitions.allItemDefinitions.ContainsKey((int)item.itemIndex)&&entry.Group.Tier(item.itemIndex)>0)return false;
            var q=entry.Group.Snapshot(master.inventory,item.itemIndex,count);if(next)q=q.Add(entry.Group.Tier(item.itemIndex),1);
            QCounts? best=null;
            if(TeamScoped.Contains(entry.Id)||entry.Id=="GalvanicCore")
            {
                var highest=new QCounts();
                foreach(var player in PlayerCharacterMasterController.instances)if(player.master&&player.master.inventory)
                {
                    var owned=entry.Group.Snapshot(player.master.inventory,entry.Item.itemIndex,0);
                    if(owned.HighestTier>highest.HighestTier)highest=owned;
                }
                best=highest;
            }
            var effectCounts=TeamScoped.Contains(entry.Id)&&best.HasValue?best.Value:q;
            if(effectCounts.QualityTotal==0)return false;
            string baseline=entry.Dlc?"":MoreQualityPresentation.FilterBase(entry.Id,starstorm.Combined(entry.Item,master,q,next,true));
            string extra=More033Rules.Render(entry.Id,effectCounts,starstorm.mode,false,best);
            if(TeamScoped.Contains(entry.Id))extra=AdditionalItemRules.Note("Shared effect: uses the highest-quality player holder.")+extra;
            var body=master.GetBody();
            if(!entry.Dlc)
            {
                if(entry.Id=="CoffeeBag")extra+=Display.Row("Extra independent bean roll",More033Rules.BeanExtraRoll(entry.Numbers.Read("procChance"),More033Rules.Value(entry.Id,"DropChance",q))*100,"% × attack proc");
                if(entry.Id=="PortableReactor")extra+=Display.Row("Combined stage-start duration",(body&&!body.isPlayerControlled?entry.Numbers.Read("invulnTime")/4:entry.Numbers.Read("invulnTime"))+entry.Numbers.Read("stackingInvuln")*(q.Total-1)+More033Rules.Value(entry.Id,"ExtraDuration",q),"s");
            }
            if(body&&!next)extra+=Current(entry,q,body);
            result=MoreQualityPresentation.Compose(original,Language.GetString(item.descriptionToken),q,next,baseline.TrimEnd()+"\n"+extra);
            return true;
        }
        private string Current(Entry entry,QCounts q,CharacterBody body)
        {
            int Buff(string name)=>buffs.TryGetValue(name,out var buff)?body.GetBuffCount(buff):0;
            double V(string name)=>More033Rules.Value(entry.Id,name,q);
            string R(string label,double value,string unit="%")=>Display.Row("Current "+label,value,unit);
            double stored=entry.Stored!=null&&entry.Stored.Contains(body)?Convert.ToDouble(entry.Stored[body]):0;
            switch(entry.Id)
            {
                case "BloodTester":return R("Blood Rush movement speed",Buff("BloodRush")>0?V("MoveSpeed")*100:0)+R("Blood Rush attack speed",Buff("BloodRush")>0?V("AttackSpeed")*100:0)+R("Blood Rush damage",Buff("BloodRush")>0?V("Damage")*100:0);
                case "CoffeeBag":return R("bean attack speed",Buff("BuffCoffeeBag")*entry.Numbers.Read("atkSpeedBonus")*100)+R("bean movement speed",Buff("BuffCoffeeBag")*entry.Numbers.Read("moveSpeedBonus")*100);
                case "FieldAccelerator":return R("charging-zone attack speed",Buff("FieldAura"));
                case "HuntersSigil":
                    double bestCrit=0;
                    if(Buff("BuffSigilStack")>0)foreach(var member in TeamComponent.GetTeamMembers(body.teamComponent.teamIndex))if(member&&member.body&&member.body.inventory)bestCrit=Math.Max(bestCrit,More033Rules.Value(entry.Id,"Crit",entry.Group.Snapshot(member.body.inventory,entry.Item.itemIndex,0)));
                    return R("Sigil critical chance (best team holder)",bestCrit);
                case "GreenChocolate":return R("Chocolate damage",Buff("BuffChocolate")>0?Math.Max(V("BuffDamage"),entry.Numbers.Read("buffDamage"))*100:0);
                case "SwiftSkateboard":return R("kickflip buffs",Buff("BuffKickflip")," stacks")+R("kickflip attack speed",Buff("BuffKickflip")*V("AttackSpeedPerStack")*100);
                case "WatchMetronome":return R("beat-window damage",Buff("OnTheBeat")>0?V("BeatDamage")*100:0);
                case "UniversalCharger":return R("Overcharge damage",Buff("Overcharged")>0?V("OverchargeDamage")*100:0);
                case "PortableReactor":return R("Reactor damage",Buff("BuffReactor")>0?V("Damage")*100:0)+R("recorded absorbed damage",stored," damage");
                case "SanguineChalice":return R("stored blood",stored," HP")+R("stored blood-wave damage",stored*V("WaveDamage")," damage before crit");
                case "EarthboundVessel":return R("unused bonus jumps",Buff("RechargeableExtraJump")," jumps")+R("movement / attack-speed / damage bonus",V("PerJump")*(1+.5*(q.QualityTotal-1))*Buff("RechargeableExtraJump")*100);
                default:return "";
            }
        }
        internal string EquipmentExtras(EquipmentIndex index,string original)
        {
            if(!equipment.TryGetValue(index,out var entry)||ItemDefinitions.allEquipmentDefinitions.ContainsKey((int)index))return original;
            var q=new QCounts().Add(entry.tier,1);string rows=More033Rules.Render(entry.id,q,0,true);
            if(entry.id=="GreaterWarbanner")rows+=Display.Row("Effective maximum banners",Math.Max(entry.numbers.Read("maxGreaterBanners"),More033Rules.Value(entry.id,"MaxBanners",q)));
            if(entry.id=="WhiteFlag")rows+=Display.Row("Effective flag radius",entry.numbers.Read("flagRadius")*(1+More033Rules.Value(entry.id,"Radius",q))," m");
            return original+"\n\n<style=cIsUtility>MoreQuality — "+QCounts.TierName(entry.tier)+"</style>\n"+rows.TrimEnd();
        }
        private sealed class Entry{internal string Id;internal ItemDef Item;internal bool Dlc;internal QualityGroup Group;internal LiveObjectNumbers Numbers;internal IDictionary Stored;}
    }
}
