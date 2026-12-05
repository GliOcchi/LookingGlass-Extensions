using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Bootstrap;
using RoR2;

namespace LookingGlassExtensions
{
    internal sealed class StarstormAdapter
    {
        private readonly Assembly assembly;
        private readonly Dictionary<ItemIndex,StatsItem> ids = new Dictionary<ItemIndex,StatsItem>();
        private readonly Dictionary<string,ItemDef> items = new Dictionary<string,ItemDef>();
        private readonly Dictionary<string,BuffDef> buffs = new Dictionary<string,BuffDef>();
        internal readonly int mode;
        internal readonly bool reactorArmor;
        private readonly bool voidLightning;
        internal StarstormAdapter()
        {
            assembly = Chainloader.PluginInfos[Plugin.Starstorm].Instance.GetType().Assembly;
            foreach (var field in assembly.GetType("SS2.SS2Content+Items",true).GetFields(BindingFlags.Public|BindingFlags.Static))
            {
                if (field.FieldType != typeof(ItemDef)) continue;
                var item = (ItemDef)field.GetValue(null);
                if (!item || item.itemIndex == ItemIndex.None) continue;
                ids[item.itemIndex] = new StatsItem { Id=field.Name, Numbers=new LiveNumberFields(assembly.GetType("SS2.Items."+NumericType(field.Name),false)) };
                items[field.Name] = item;
            }
            foreach (var field in assembly.GetType("SS2.SS2Content+Buffs",true).GetFields(BindingFlags.Public|BindingFlags.Static))
                if (field.FieldType == typeof(BuffDef)) buffs[field.Name] = (BuffDef)field.GetValue(null);
            if (Chainloader.PluginInfos.ContainsKey(Plugin.Squared) && Plugin.SquaredSupported())
            {
                // Restart-required options are captured once, matching the hooks installed at startup.
                foreach (var pair in Chainloader.PluginInfos[Plugin.Squared].Instance.Config)
                {
                    string section=pair.Key.Section, key=pair.Key.Key;
                    if (section=="Item Changes - Erratic Gadget" && key=="Item Change") mode=Convert.ToInt32(pair.Value.BoxedValue);
                    if (section=="Item Changes - Erratic Gadget" && key=="Allow void lightning to be affected") voidLightning=(bool)pair.Value.BoxedValue;
                    if (section=="Item Changes" && key=="Portable Reactor") reactorArmor=(bool)pair.Value.BoxedValue;
                }
                Plugin.LogInfo("StarstormSquared detected: Erratic Gadget mode="+mode+", void lightning="+voidLightning+", reactor armor="+reactorArmor);
            }
            Plugin.LogInfo("Starstorm2: "+ids.Count+" active item IDs discovered.");
        }
        internal bool TryDescribe(ItemDef item, CharacterMaster master, int fallback, bool next, out string description)
        {
            description=null;
            if (!ids.TryGetValue(item.itemIndex,out var stats)) return false;
            string id=stats.Id;
            int n=master && master.inventory ? master.inventory.GetItemCountEffective(item.itemIndex) : Math.Max(0,fallback);
            if (next) n++;
            if (n <= 0) return false;
            string output=Render(stats.Id,n,master,next,stats.Numbers.Read);
            if (output==null) return false;
            description="Total with "+Display.Utility(n+" "+(n==1?"copy":"copies"))+":\n"+output.TrimEnd();
            return true;
        }
        internal string Combined(ItemDef item,CharacterMaster master,QCounts counts,bool next,bool modern=false)
        {
            if(!ids.TryGetValue(item.itemIndex,out var stats))return "";
            double Read(string name)=>modern?More033Rules.BaseNumber(stats.Id,name,stats.Numbers.Read(name),counts):MoreQualityRules.BaseNumber(stats.Id,name,stats.Numbers.Read(name),counts);
            return Render(stats.Id,counts.Total,master,next,Read)??"";
        }
        private string Render(string id,int n,CharacterMaster master,bool next,Func<string,double> numbers)
        {
            var body=master ? master.GetBody() : null;
            int Item(string name) => master && master.inventory && items.TryGetValue(name,out var found) ? master.inventory.GetItemCountEffective(found) : 0;
            int Buff(string name) => body && buffs.TryGetValue(name,out var found) && found ? body.GetBuffCount(found) : 0;
            int Team(string name)
            {
                if (!items.TryGetValue(name,out var found)) return 0;
                int total=0;
                foreach(var playerMaster in PlayerCharacterMasterController.instances)
                    if(playerMaster.master && playerMaster.master.inventory) total+=playerMaster.master.inventory.GetItemCountEffective(found);
                return total+(next && name==id ? 1 : 0);
            }
            return StarstormRules.Render(id,n,numbers,Item,Buff,mode,reactorArmor,voidLightning,body ? body.isPlayerControlled : true,Team,body ? body.level : 1);
        }
        private sealed class StatsItem { internal string Id; internal LiveNumberFields Numbers; }
        internal static string NumericType(string id)=>id=="UraniumHorseshoe"?"UraniumHoreshoe":id;
    }
}

