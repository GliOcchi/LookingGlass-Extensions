using System;
namespace LookingGlassExtensions
{
    internal static class AdditionalItemRules
    {
        internal static bool Supports(string pack,string id)=>pack=="classic"?ClassicItemRules.Supports(id):pack=="faithful"?FaithfulRules.Supports(id):pack=="void"?VanillaVoidRules.Supports(id):pack=="fortunes"?FortunesRules.Supports(id):pack=="lost"?LostItemRules.Supports(id):pack=="ethranet"&&id=="ClippyItem";
        internal static string Render(string pack,string id,QCounts q,Func<string,double> f,ContentState state)=>pack=="classic"?ClassicItemRules.Render(id,q.Total,f,state):pack=="faithful"?FaithfulRules.Render(id,q,f,state):pack=="void"?VanillaVoidRules.Render(id,q.Total,f,state):pack=="fortunes"?FortunesRules.Render(id,q.Total,f,state):pack=="lost"?LostItemRules.Render(id,q.Total,f,state):pack=="ethranet"?Display.Row("Absorbed Pink effects",Math.Max(0,q.Total-1))+Note("Each unique stored effect is retained once; inspect its exact roll on Clippy's site."):"";
        internal static double Linear(int n,double first,double extra)=>n<=0?0:first+extra*(n-1);
        internal static double Clamp(double value,double min,double max)=>Math.Max(min,Math.Min(max,value));
        internal static string Note(string text)=>Display.Stack(text)+"\n";
    }
}
