using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Bootstrap;
using LookingGlass.ItemStatsNameSpace;
using RoR2;

namespace LookingGlassExtensions
{
    internal sealed class MoreQualityAdapter
    {
        private readonly StarstormAdapter starstorm;
        private readonly Dictionary<ItemIndex,Entry> items=new Dictionary<ItemIndex,Entry>();
        private readonly Dictionary<EquipmentIndex,EquipmentEntry> equipment=new Dictionary<EquipmentIndex,EquipmentEntry>();
        private readonly Dictionary<string,BuffDef> buffs=new Dictionary<string,BuffDef>(StringComparer.Ordinal);
        internal MoreQualityAdapter(StarstormAdapter starstorm)
        {
            this.starstorm=starstorm;
            var more=Chainloader.PluginInfos[Plugin.MoreQuality].Instance.GetType().Assembly;
            var ss2=Chainloader.PluginInfos[Plugin.Starstorm].Instance.GetType().Assembly;
            var content=more.GetType("MoreQuality.QualityContent",true);
            var itemGroup=content.GetMethod("Group",BindingFlags.Public|BindingFlags.Static,null,new[]{typeof(ItemDef)},null);
            var equipmentGroup=content.GetMethod("Group",BindingFlags.Public|BindingFlags.Static,null,new[]{typeof(EquipmentDef)},null);
            int families=0,equipmentFamilies=0;
            foreach(var field in ss2.GetType("SS2.SS2Content+Items",true).GetFields(BindingFlags.Public|BindingFlags.Static))
            {
                if(field.FieldType!=typeof(ItemDef))continue;
                var item=(ItemDef)field.GetValue(null);if(!item)continue;
                object group=itemGroup.Invoke(null,new object[]{item});if(group==null)continue;
                var t=group.GetType();
                ItemIndex Index(string name)=>(ItemIndex)t.GetProperty(name+"ItemIndex").GetValue(group);
                var indices=new[]{item.itemIndex,Index("Uncommon"),Index("Rare"),Index("Epic"),Index("Legendary")};
                var entry=new Entry{Group=new QualityGroup(field.Name,indices),Item=item,Numbers=new LiveNumberFields(ss2.GetType("SS2.Items."+StarstormAdapter.NumericType(field.Name),true))};
                foreach(var index in indices)if(index!=ItemIndex.None)items.Add(index,entry);
                families++;
            }
            foreach(var field in ss2.GetType("SS2.SS2Content+Equipments",true).GetFields(BindingFlags.Public|BindingFlags.Static))
            {
                if(field.FieldType!=typeof(EquipmentDef))continue;
                var def=(EquipmentDef)field.GetValue(null);if(!def)continue;
                object group=equipmentGroup.Invoke(null,new object[]{def});if(group==null)continue;
                var t=group.GetType();int tier=0;
                foreach(string name in new[]{"Uncommon","Rare","Epic","Legendary"})
                {
                    tier++;
                    var index=(EquipmentIndex)t.GetProperty(name+"EquipmentIndex").GetValue(group);
                    if(index!=EquipmentIndex.None)equipment.Add(index,new EquipmentEntry{Id=field.Name,Tier=tier,Numbers=new LiveNumberFields(ss2.GetType("SS2.Equipments."+field.Name,true))});
                }
                equipmentFamilies++;
            }
            void Collect(Type type)
            {
                foreach(var field in type.GetFields(BindingFlags.Public|BindingFlags.Static))
                    if(field.FieldType==typeof(BuffDef)) { var buff=(BuffDef)field.GetValue(null);if(buff)buffs[field.Name]=buff; }
            }
            Collect(ss2.GetType("SS2.SS2Content+Buffs",true)); Collect(more.GetType("MoreQuality.CustomBuffs",true));
            Plugin.LogInfo("MoreQuality 0.1.0: "+families+" item families and "+equipmentFamilies+" equipment families mapped; tooltip reads only.");
        }
        internal bool TryDescribe(ItemDef item,int count,CharacterMaster master,bool next,string fallback,out string result)
        {
            result=null;
            if(!master || !master.inventory || !items.TryGetValue(item.itemIndex,out var entry))return false;
            int tier=entry.Group.Tier(item.itemIndex);
            if(tier>0 && ItemDefinitions.allItemDefinitions.ContainsKey((int)item.itemIndex))return false;
            var q=entry.Group.Snapshot(master.inventory,item.itemIndex,count);
            if(next)q=q.Add(tier,1);
            if(q.QualityTotal==0)return false;
            var body=master.GetBody();
            var state=State(entry,q,body,next);
            string baseline=starstorm.Combined(entry.Item,master,q,next);
            baseline=MoreQualityPresentation.FilterBase(entry.Group.Id,baseline);
            string extra=MoreQualityRules.Render(entry.Group.Id,q,entry.Numbers.Read,state,starstorm.mode,body?body.isPlayerControlled:true);
            result=MoreQualityPresentation.Compose(fallback,Language.GetString(item.descriptionToken),q,next,baseline.TrimEnd()+"\n"+extra);
            return true;
        }
        private MoreQualityState State(Entry entry,QCounts q,CharacterBody body,bool preview)
        {
            var state=new MoreQualityState{Available=body && !preview};
            if(!state.Available)return state;
            int Buff(string name)=>buffs.TryGetValue(name,out var buff)?body.GetBuffCount(buff):0;
            switch(entry.Group.Id)
            {
                case "BloodTester":state.Active=Buff("BloodRush")>0;break;
                case "CoffeeBag":state.Stacks=Buff("BuffCoffeeBag");break;
                case "GreenChocolate":state.Active=Buff("BuffChocolate")>0;break;
                case "WatchMetronome":state.Active=Buff("BuffWatchMetronome")>0;break;
                case "PortableReactor":state.Active=Buff("BuffReactor")>0;break;
                case "SwiftSkateboard":state.Stacks=Buff("BuffKickflip");break;
                case "FieldAccelerator":state.Stacks=Buff("FieldAura");break;
                case "HuntersSigil":
                    state.Active=Buff("BuffSigilStack")>0;
                    if(state.Active)
                        foreach(var member in TeamComponent.GetTeamMembers(body.teamComponent.teamIndex))
                            if(member && member.body && member.body.inventory)
                            {
                                var counts=entry.Group.Snapshot(member.body.inventory,entry.Item.itemIndex,0);
                                state.TeamValue=Math.Max(state.TeamValue,MoreQualityRules.Value("HuntersSigil","Crit",counts,true));
                            }
                    break;
                case "GalvanicCore":
                    foreach(var player in PlayerCharacterMasterController.instances)
                    {
                        var other=player.master?player.master.GetBody():null;
                        if(other && other.inventory)state.TeamTier=Math.Max(state.TeamTier,entry.Group.Snapshot(other.inventory,entry.Item.itemIndex,0).HighestTier);
                    }
                    break;
            }
            return state;
        }
        internal string EquipmentExtras(CharacterMaster master,EquipmentIndex index,string original)
        {
            // Use the hovered index, never infer its tier from a different active equipment slot.
            if(!equipment.TryGetValue(index,out var entry) || ItemDefinitions.allEquipmentDefinitions.ContainsKey((int)index))return original;
            string text=MoreQualityRules.Equipment(entry.Id,entry.Tier,entry.Numbers.Read);
            return string.IsNullOrWhiteSpace(text)?original:original+"\n\n<style=cIsUtility>MoreQuality — "+QCounts.TierName(entry.Tier)+"</style>\n"+text.TrimEnd();
        }
        private sealed class Entry { internal QualityGroup Group; internal ItemDef Item; internal LiveNumberFields Numbers; }
        private sealed class EquipmentEntry { internal string Id;internal int Tier;internal LiveNumberFields Numbers; }
    }
}
