using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Bootstrap;
using RoR2;

namespace LookingGlassExtensions
{
    internal sealed class QualityBuffModule : IDisposable
    {
        private readonly Dictionary<string,BuffText> definitions=new Dictionary<string,BuffText>(StringComparer.Ordinal);
        private readonly Dictionary<Language,Dictionary<string,string>> owned=new Dictionary<Language,Dictionary<string,string>>();
        private bool warned;
        // GameLibs publicizes private game members for compilation, but the runtime field is private.
        // Read its table through cached reflection only during language registration/cleanup.
        private static readonly FieldInfo tokenTableField=typeof(Language).GetField("stringsByToken",BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public)
            ?? throw new MissingFieldException(typeof(Language).FullName,"stringsByToken");
        private static IDictionary<string,string> TokenTable(Language language)=>(IDictionary<string,string>)tokenTableField.GetValue(language);
        internal void Install()
        {
            var assembly=Chainloader.PluginInfos[Plugin.Quality].Instance.GetType().Assembly;
            var groups=assembly.GetType("ItemQualities.ItemQualitiesContent+BuffQualityGroups",true);
            foreach(var field in groups.GetFields(BindingFlags.Public|BindingFlags.Static))
            {
                if(field.FieldType.FullName!="ItemQualities.BuffQualityGroup")continue;
                var group=field.GetValue(null);if(group==null)continue;
                int tier=0;
                foreach(string name in new[]{"Uncommon","Rare","Epic","Legendary"})
                {
                    tier++;
                    if(!QualityBuffTexts.TryGroup(field.Name,tier,out var text))continue;
                    var index=(BuffIndex)group.GetType().GetProperty(name+"BuffIndex").GetValue(group);
                    var buff=BuffCatalog.GetBuffDef(index);
                    if(buff && !definitions.ContainsKey(buff.name))definitions.Add(buff.name,text);
                }
            }
            var singles=assembly.GetType("ItemQualities.ItemQualitiesContent+Buffs",true);
            foreach(var field in singles.GetFields(BindingFlags.Public|BindingFlags.Static))
            {
                if(field.FieldType!=typeof(BuffDef)||!QualityBuffTexts.TrySingle(field.Name,out var text))continue;
                var buff=(BuffDef)field.GetValue(null);
                if(buff && !definitions.ContainsKey(buff.name))definitions.Add(buff.name,text);
            }
            RegisterCurrent();
            Language.onCurrentLanguageChanged+=RegisterCurrent;
            Plugin.LogInfo("Quality buff text definitions loaded: "+definitions.Count+" buffs.");
        }
        private void RegisterCurrent()
        {
            try
            {
                Register(Language.currentLanguage);
                var english=Language.FindLanguageByName("en");
                if(english!=null && english!=Language.currentLanguage && english.stringsLoaded)Register(english);
            }
            catch(Exception ex){if(!warned){warned=true;Plugin.Warn("Quality buff language registration fallback: "+ex);}}
        }
        private void Register(Language language)
        {
            if(language==null)return;
            if(!owned.TryGetValue(language,out var tokens))owned.Add(language,tokens=new Dictionary<string,string>(StringComparer.Ordinal));
            // Same token convention as LookingGlass's API, through the game's verified public setter.
            void Setup(string name,string value)=>language.SetStringByToken("LG_TOKEN_"+name,value);
            var live=TokenTable(language);
            int added=0;
            foreach(var entry in definitions)
                if(BuffTokenRegistration.Add(live,tokens,entry.Key,entry.Value,Setup))added++;
            Plugin.LogInfo("Quality buff text registration: "+added+" new token pairs; existing registrations preserved.");
        }
        public void Dispose()
        {
            Language.onCurrentLanguageChanged-=RegisterCurrent;
            foreach(var language in owned)BuffTokenRegistration.RemoveOwned(TokenTable(language.Key),language.Value);
            owned.Clear();definitions.Clear();
        }
    }
}
