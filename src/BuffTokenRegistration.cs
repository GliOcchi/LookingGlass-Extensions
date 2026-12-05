using System;
using System.Collections.Generic;

namespace LookingGlassExtensions
{
    internal static class BuffTokenRegistration
    {
        internal static bool Add(IDictionary<string,string> live,IDictionary<string,string> owned,string buffName,BuffText text,Action<string,string> setup)
        {
            string name="NAME_"+buffName, description="DESCRIPTION_"+buffName;
            string nameKey="LG_TOKEN_"+name, descriptionKey="LG_TOKEN_"+description;
            // Preserve any dedicated integration, including a partially registered pair.
            if(live.ContainsKey(nameKey)||live.ContainsKey(descriptionKey))return false;
            setup(name,text.Name);owned[nameKey]=text.Name;
            setup(description,text.Description);owned[descriptionKey]=text.Description;
            return true;
        }
        internal static void RemoveOwned(IDictionary<string,string> live,IDictionary<string,string> owned)
        {
            foreach(var token in owned)
                if(live.TryGetValue(token.Key,out var value)&&value==token.Value)live.Remove(token.Key);
        }
    }
}
