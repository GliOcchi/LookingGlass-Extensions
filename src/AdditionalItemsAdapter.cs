using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Security.Cryptography;
using BepInEx.Bootstrap;
using LookingGlass.ItemStatsNameSpace;
using RoR2;

namespace LookingGlassExtensions
{
    internal sealed class AdditionalItemsAdapter
    {
        private readonly Dictionary<ItemIndex,Entry> items=new Dictionary<ItemIndex,Entry>();
        private readonly Dictionary<EquipmentIndex,Entry> equipment=new Dictionary<EquipmentIndex,Entry>();
        private readonly Dictionary<ItemIndex,ItemIndex[]> families=new Dictionary<ItemIndex,ItemIndex[]>();
        private readonly HashSet<string> warned=new HashSet<string>();
        internal bool HasEntries => items.Count != 0 || equipment.Count != 0;
        internal const string Faithful="SpilledSoup.Faithful",Classic="com.RiskySleeps.ClassicItemsReturns",Void="com.Zenithrium.vanillaVoid",Fortunes="com.FortunesTeam.FortunesFromTheScrapyard",Lost="Phreel.Starstorm2Lost",Ethranet="local.ethranet.explorer";
        internal const string FortunesHash="29853B4C3286DF6C5B43AAB78D081136054AB0707A7DCACA225DFD4FFF287ED9";
        private const string Fortunes105Hash = "7293E72C6A2823D23643D002A018F4A8F8547DC3DF822E8EBD1627A0E5606921";
        private const BindingFlags All=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance;
        internal AdditionalItemsAdapter()
        {
            MapFamilies();
            void Guard(string name,Action setup){try{setup();}catch(Exception ex){Plugin.Warn(name+" item integration fallback: "+ex);}}
            Guard("Classic Items Returns",()=>Singleton(Classic,"3.6.17","ClassicItemsReturns.Items.","ClassicItemsReturns.Equipment.","classic"));
            Guard("VanillaVoid",()=>Singleton(Void,"1.7.2","vanillaVoid.Items.","vanillaVoid.Equipment.","void"));
            Guard("Fortunes",()=>
            {
                if(Chainloader.PluginInfos.TryGetValue(Fortunes,out var installed))
                {
                    using var hash = SHA256.Create();
                    using var stream = File.OpenRead(installed.Location);
                    string fingerprint = BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", "");
                    if (fingerprint != FortunesHash && fingerprint != Fortunes105Hash)
                    {
                        Plugin.Warn("Fortunes binary differs from the audited 1.0.4 and 1.0.5 releases; preserving native tooltips.");
                        return;
                    }
                }
                Static(Fortunes,"1.0.0","FortunesFromTheScrapyard.FFTSContent","FortunesFromTheScrapyard.Items.","FortunesFromTheScrapyard.Equipments.","fortunes");
            });
            Guard("Starstorm2Lost",()=>Static(Lost,"0.1.0",null,"Starstorm2Lost.Content.Items.","Starstorm2Lost.Content.Equipment.","lost","0.1.2"));
            Guard("Ethranet",()=>Static(Ethranet,"0.7.4",null,"EntertainmentPack.ClippyItem","EntertainmentPack.PortableComputer","ethranet"));
            Guard("Faithful",()=>
            {
                if(!Plugin.Supported(Faithful,"1.5.13"))return;
                if(Chainloader.PluginInfos.ContainsKey(Plugin.Quality)&&!Plugin.Supported(Plugin.Quality,"0.8.5", "0.8.6"))return;
                var asm=Chainloader.PluginInfos[Faithful].Instance.GetType().Assembly;
                var registry=(IDictionary)asm.GetType("Faithful.Utils",true).GetProperty("Items",All).GetValue(null);
                foreach(DictionaryEntry pair in registry)
                {
                    object owner=pair.Value;var type=owner.GetType();
                    object main=type.GetProperty("MainItem",All).GetValue(owner);
                    if(main==null)continue;
                    var def=(ItemDef)main.GetType().GetField("itemDef",All).GetValue(main);
                    Add("faithful",type.Name,type,owner,def,null,asm);
                }
            });
            Plugin.LogInfo("Additional item integrations: "+items.Count+" item indices and "+equipment.Count+" equipment indices mapped; native calculators take precedence.");
        }
        private void MapFamilies()
        {
            if(!Plugin.Supported(Plugin.Quality,"0.8.5", "0.8.6"))return;
            var asm=Chainloader.PluginInfos[Plugin.Quality].Instance.GetType().Assembly;
            var catalog=asm.GetType("ItemQualities.QualityCatalog",true);
            int count=(int)catalog.GetProperty("ItemQualityGroupCount",All).GetValue(null);
            var index=asm.GetType("ItemQualities.ItemQualityGroupIndex",true);
            var get=catalog.GetMethod("GetItemQualityGroup",All,null,new[]{index},null);
            for(int i=0;i<count;i++)
            {
                object group=get.Invoke(null,new[]{Enum.ToObject(index,i)});var type=group.GetType();
                var b=(ItemIndex)type.GetField("BaseItemIndex",All).GetValue(group);if(b==ItemIndex.None)continue;
                ItemIndex Read(string tier)=>(ItemIndex)type.GetProperty(tier+"ItemIndex",All).GetValue(group);
                families[b]=new[]{b,Read("Uncommon"),Read("Rare"),Read("Epic"),Read("Legendary")};
            }
        }
        private void Singleton(string guid,string version,string itemPrefix,string equipmentPrefix,string pack)
        {
            if(!Plugin.Supported(guid,version))return;
            var asm=Chainloader.PluginInfos[guid].Instance.GetType().Assembly;
            foreach(var type in asm.GetTypes())
            {
                if(type.IsAbstract || !AdditionalItemRules.Supports(pack,type.Name) || !(type.FullName.StartsWith(itemPrefix,StringComparison.Ordinal)||type.FullName.StartsWith(equipmentPrefix,StringComparison.Ordinal)))continue;
                object owner=null;
                for(Type parent=type;parent!=null;parent=parent.BaseType)
                {
                    var property=parent.GetProperty("Instance",All|BindingFlags.DeclaredOnly)??parent.GetProperty("instance",All|BindingFlags.DeclaredOnly);
                    if(property!=null && property.GetMethod.IsStatic){owner=property.GetValue(null);break;}
                }
                if(owner==null)continue;
                var item=type.GetField("ItemDef",All)?.GetValue(owner) as ItemDef;
                var eq=type.GetField("EquipmentDef",All)?.GetValue(owner) as EquipmentDef;
                Add(pack,type.Name,type,owner,item,eq,asm);
            }
        }
        private void Static(string guid,string version,string catalog,string itemPrefix,string equipmentPrefix,string pack,string alternateVersion=null)
        {
            var versions = alternateVersion == null ? new[] { version } : new[] { version, alternateVersion };
            if (!Plugin.Supported(guid, versions)) return;
            var asm=Chainloader.PluginInfos[guid].Instance.GetType().Assembly;
            if(catalog!=null)
            {
                foreach(string category in new[]{"Items","Equipments"})
                    foreach(var field in asm.GetType(catalog+"+"+category,true).GetFields(All))
                    {
                        if(!field.IsStatic || (field.FieldType!=typeof(ItemDef)&&field.FieldType!=typeof(EquipmentDef)))continue;
                        var type=asm.GetType((category=="Items"?itemPrefix:equipmentPrefix)+field.Name,false)??asm.GetType(catalog+"+"+category,true);
                        var value=field.GetValue(null);Add(pack,field.Name,type,null,value as ItemDef,value as EquipmentDef,asm);
                    }
            }
            else foreach(var type in asm.GetTypes())
            {
                if(!(type.FullName.StartsWith(itemPrefix,StringComparison.Ordinal)||type.FullName.StartsWith(equipmentPrefix,StringComparison.Ordinal)))continue;
                var item=(type.GetField("itemDef",All)??type.GetField("Definition",All))?.GetValue(null) as ItemDef;
                var eq=(type.GetField("equipmentDef",All)??type.GetField("Definition",All))?.GetValue(null) as EquipmentDef;
                Add(pack,type.Name,type,null,item,eq,asm);
            }
        }
        private void Add(string pack,string id,Type type,object owner,ItemDef item,EquipmentDef eq,Assembly asm)
        {
            if(!item && !eq)return;
            if(!AdditionalItemRules.Supports(pack,id))return;
            var entry=new Entry{Pack=pack,Id=id,Numbers=new LiveObjectNumbers(type,owner)};
            if(pack=="fortunes"&&(id=="SprayCan"||id=="MoonshineFlask"))
            {
                string fieldName=id=="SprayCan"?"uses":"savedDamage";
                entry.ComponentType=type.GetNestedTypes(BindingFlags.Public|BindingFlags.NonPublic).FirstOrDefault(t=>typeof(UnityEngine.Component).IsAssignableFrom(t)&&t.GetField(fieldName,All)!=null);
                if(entry.ComponentType!=null)
                {
                    var value=Expression.Parameter(typeof(object),"component");
                    entry.ReadAmount=Expression.Lambda<Func<object,double>>(Expression.Convert(Expression.Field(Expression.Convert(value,entry.ComponentType),entry.ComponentType.GetField(fieldName,All)),typeof(double)),value).Compile();
                }
            }
            void Buffs(Type t,object o)
            {
                if(t==null)return;
                foreach(var field in t.GetFields(All))
                {
                    if(!field.IsStatic&&o==null)continue;
                    if(field.FieldType==typeof(BuffDef)){var b=field.GetValue(field.IsStatic?null:o) as BuffDef;if(b)entry.Buffs[field.Name]=b;}
                    else if(field.FieldType.FullName=="Faithful.Buff")
                    {
                        object b=field.GetValue(field.IsStatic?null:o);var def=b==null?null:field.FieldType.GetField("buffDef",All)?.GetValue(b) as BuffDef;if(def)entry.Buffs[field.Name]=def;
                    }
                }
                foreach(var nested in t.GetNestedTypes(BindingFlags.Public|BindingFlags.NonPublic))Buffs(nested,null);
            }
            Buffs(type,owner);Buffs(asm.GetType("ClassicItemsReturns.Modules.Buffs"),null);Buffs(asm.GetType("FortunesFromTheScrapyard.FFTSContent+Buffs"),null);
            if(item && item.itemIndex!=ItemIndex.None)
            {
                ItemIndex[] indices=families.TryGetValue(item.itemIndex,out var family)?family:new[]{item.itemIndex,ItemIndex.None,ItemIndex.None,ItemIndex.None,ItemIndex.None};
                entry.Group=new QualityGroup(id,indices);
                foreach(var index in indices)if(index!=ItemIndex.None)items[index]=entry;
            }
            if(eq&&eq.equipmentIndex!=EquipmentIndex.None)equipment[eq.equipmentIndex]=entry;
        }
        private ContentState State(Entry entry,CharacterMaster master,bool preview)
        {
            var body=master?master.GetBody():null;
            int teamCount=0;
            bool teamKnown=(entry.Id=="CounterfeitCurrency"||entry.Id=="SpaciousUmbrella") && master && entry.Group!=null;
            if(teamKnown&&entry.Id=="CounterfeitCurrency")
                foreach(var player in PlayerCharacterMasterController.instances)
                    if(player.master && player.master.teamIndex==master.teamIndex && player.master.inventory)teamCount+=player.master.inventory.GetItemCountEffective(entry.Group.Indices[0]);
            if(teamKnown&&entry.Id=="SpaciousUmbrella")
                foreach(var player in CharacterMaster.readOnlyInstancesList)
                    if(player.teamIndex==TeamIndex.Player&&player.hasBody&&(!player.playerCharacterMasterController||player.playerCharacterMasterController.isConnected)&&player.inventory)teamCount+=player.inventory.GetItemCountEffective(entry.Group.Indices[0]);
            if(preview && teamKnown && master.teamIndex==TeamIndex.Player)teamCount++;
            bool hasAmount=false;double amount=0;
            if(body&&!preview&&entry.ReadAmount!=null){var component=body.GetComponent(entry.ComponentType);if(component){hasAmount=true;amount=entry.ReadAmount(component);}}
            int Count(string name)=>entry.Buffs.TryGetValue(name,out var buff)?body.GetBuffCount(buff):0;
            return new ContentState{Available=body && !preview,Level=body?body.level:1,
                HealthFraction=body&&body.healthComponent?body.healthComponent.combinedHealthFraction:1,Buff=body?Count:null,TeamCount=teamCount,TeamCountKnown=teamKnown,HasAmount=hasAmount,Amount=amount};
        }
        internal bool TryDescribe(ItemDef item,int count,CharacterMaster master,bool next,string original,out string result)
        {
            result=null;if(!item||!items.TryGetValue(item.itemIndex,out var entry)||ItemDefinitions.allItemDefinitions.ContainsKey((int)item.itemIndex))return false;
            try
            {
                var q=entry.Group.Snapshot(master?master.inventory:null,item.itemIndex,count);if(next)q=q.Add(entry.Group.Tier(item.itemIndex),1);if(q.Total==0)return false;
                string rows=AdditionalItemRules.Render(entry.Pack,entry.Id,q,entry.Numbers.Read,State(entry,master,next));
                if(string.IsNullOrWhiteSpace(rows))return false;
                string heading=(next?"After this pickup":"Item totals")+(q.QualityTotal>0?" — normal + Quality":"");
                result=Append(original,"<style=cIsUtility>"+heading+"</style>\n"+rows);return true;
            }
            catch(Exception ex){if(warned.Add(entry.Pack+entry.Id))Plugin.Warn("Additional item fallback for "+entry.Pack+"/"+entry.Id+": "+ex);return false;}
        }
        internal string EquipmentExtras(CharacterMaster master,EquipmentIndex index,string original)
        {
            if(!equipment.TryGetValue(index,out var entry)||ItemDefinitions.allEquipmentDefinitions.ContainsKey((int)index))return original;
            try {string rows=AdditionalItemRules.Render(entry.Pack,entry.Id,new QCounts(1,0,0,0,0),entry.Numbers.Read,State(entry,master,false));return string.IsNullOrWhiteSpace(rows)?original:original+"\n\n"+rows.TrimEnd();}
            catch(Exception ex){if(warned.Add(entry.Pack+entry.Id))Plugin.Warn("Additional equipment fallback for "+entry.Id+": "+ex);return original;}
        }
        private static string Append(string original,string rows)
        {
            bool sized=original.EndsWith("</size>",StringComparison.Ordinal);
            return Display.Append(sized?original.Substring(0,original.Length-7):original,rows)+(sized?"</size>":"");
        }
        private sealed class Entry
        {
            internal string Pack,Id;internal QualityGroup Group;internal LiveObjectNumbers Numbers;internal Type ComponentType;internal Func<object,double> ReadAmount;
            internal readonly Dictionary<string,BuffDef> Buffs=new Dictionary<string,BuffDef>(StringComparer.Ordinal);
        }
    }
}
