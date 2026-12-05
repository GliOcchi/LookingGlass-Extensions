using System;
using System.Text;

namespace LookingGlassExtensions
{
    internal static class QualityBaselinePolicy
    {
        private static readonly string[] attack={"Attack Speed:"}, move={"Movement Speed:"}, sprint={"Sprint Bonus:","Actual Movement Speed:"}, jumps={"Extra Jumps:"}, health={"Health Bonus:"};
        private static string[] Labels(string id,QCounts counts)
        {
            if(counts.QualityTotal==0) return null;
            switch(id)
            {
                case "Syringe":return attack;
                case "Hoof":return move;
                case "SprintBonus":return sprint;
                case "Feather":return jumps;
                // Only Uncommon Pearl modifies health, and only then is a final health total rendered.
                case "Pearl":return counts.U>0?health:null;
                default:return null;
            }
        }
        internal static bool HasFinalTotals(string id,QCounts counts)=>Labels(id,counts)!=null;
        internal static string Filter(string id,QCounts counts,string text,int calculationsStart=0)
        {
            var labels=Labels(id,counts);
            if(labels==null || string.IsNullOrEmpty(text))return text;
            int contentEnd=text.EndsWith("</size>",StringComparison.Ordinal)?text.Length-7:text.Length;
            int copyStart=0;
            StringBuilder result=null;
            for(int start=calculationsStart;start<contentEnd;)
            {
                int end=text.IndexOf('\n',start);
                if(end<0 || end>contentEnd)end=contentEnd;
                var line=text.AsSpan(start,end-start).TrimStart();
                // LG colors the label itself. Skip its opening tags without regex or a plain-text copy.
                while(line.Length>0 && line[0]=='<')
                {
                    int close=line.IndexOf('>'); if(close<0)break;
                    line=line.Slice(close+1).TrimStart();
                }
                bool remove=false;
                foreach(string label in labels)
                    if(line.StartsWith(label.AsSpan(),StringComparison.OrdinalIgnoreCase)){remove=true;break;}
                int next=end<contentEnd?end+1:end;
                if(remove)
                {
                    if(result==null)result=new StringBuilder(text.Length);
                    result.Append(text,copyStart,start-copyStart);
                    copyStart=next;
                }
                start=next;
            }
            if(result==null)return text;
            return result.Append(text,copyStart,text.Length-copyStart).ToString();
        }
    }
}
