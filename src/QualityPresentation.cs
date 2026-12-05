using System;

namespace LookingGlassExtensions
{
    internal static class QualityPresentation
    {
        internal static string Compose(bool vanilla, string original, string hoveredDescription, string baseStats, QCounts counts, bool next, string extra,string familyId=null)
        {
            bool totals=QualityBaselinePolicy.HasFinalTotals(familyId,counts);
            if(totals)
            {
                if(vanilla && !string.IsNullOrEmpty(hoveredDescription))
                {
                    int descriptionStart=original.IndexOf(hoveredDescription,StringComparison.Ordinal);
                    if(descriptionStart>=0)original=QualityBaselinePolicy.Filter(familyId,counts,original,descriptionStart+hoveredDescription.Length);
                }
                else if(!vanilla)baseStats=QualityBaselinePolicy.Filter(familyId,counts,baseStats);
            }
            string details = next && !vanilla ? "<style=cIsUtility>After this pickup</style>\n" : "";
            details += "Family total: " + Display.Utility(counts.Total.ToString()) + " " + Display.Stack(counts.Mix()) + "\n";
            if (!vanilla && !string.IsNullOrWhiteSpace(baseStats))
                details += "<style=cIsUtility>Base stats — all copies</style>" + baseStats + "\n";
            if (!string.IsNullOrWhiteSpace(extra)) details += (totals?"<style=cIsUtility>Combined item effects</style>\n":"<style=cIsUtility>Quality effects — combined</style>\n") + extra;
            else details += "<style=cStack>Additional quality mechanics: see the quality variant's description.</style>\n";
            details += "\nHighest active quality: " + Display.Utility(QCounts.TierName(counts.HighestTier));

            // Vanilla retains the complete LookingGlass description, calculations and preview heading.
            // A variant retains its own description, never the highest tier's replacement description.
            if (vanilla)
            {
                bool sized = original.EndsWith("</size>", StringComparison.Ordinal);
                return Display.Append(sized ? original.Substring(0, original.Length - 7) : original, details) + (sized ? "</size>" : "");
            }
            string result = Display.Append(hoveredDescription, details);
            if (!original.StartsWith("<size=", StringComparison.Ordinal)) return result;
            int end = original.IndexOf('>');
            return end < 0 ? result : original.Substring(0, end + 1) + result + "</size>";
        }
    }
}
