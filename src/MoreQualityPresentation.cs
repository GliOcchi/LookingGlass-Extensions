using System;
using System.Collections.Generic;
namespace LookingGlassExtensions
{
    internal static class MoreQualityPresentation
    {
        internal static string FilterBase(string id,string text)
        {
            string remove=id=="FieldAccelerator"?"Charge per kill:":id=="PortableReactor"?"Stage-start duration:":null;
            if(remove!=null)
            {
                var kept=new List<string>();
                foreach(string line in text.Split('\n'))if(!line.StartsWith(remove,StringComparison.Ordinal))kept.Add(line);
                text=string.Join("\n",kept);
            }
            return id=="CoffeeBag"?text.Replace("Bean drop chance:","Base bean roll:"):text;
        }
        internal static string Compose(string original,string description,QCounts q,bool next,string stats)
        {
            string text=Display.Append(description,(next?"<style=cIsUtility>After this pickup</style>\n":"")+
                "Family total: "+Display.Utility(q.Total.ToString())+" "+Display.Stack(q.Mix())+"\n"+
                "<style=cIsUtility>Combined item effects</style>\n"+stats.TrimEnd());
            if(!original.StartsWith("<size=",StringComparison.Ordinal))return text;
            int end=original.IndexOf('>');return end<0?text:original.Substring(0,end+1)+text+"</size>";
        }
    }
}
