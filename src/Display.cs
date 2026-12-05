using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace LookingGlassExtensions
{
    internal static class Display
    {
        internal static string N(double n) => n.ToString("0.##", CultureInfo.InvariantCulture);
        internal static string Damage(string text) => "<style=cIsDamage>" + text + "</style>";
        internal static string Utility(string text) => "<style=cIsUtility>" + text + "</style>";
        internal static string Healing(string text) => "<style=cIsHealing>" + text + "</style>";
        internal static string Stack(string text) => "<style=cStack>" + text + "</style>";
        internal static string Row(string label, double value, string unit = "", string style = "cIsUtility") => label + ": <style=" + style + ">" + N(value) + unit + "</style>\n";
        internal static string Append(string original, string details) => string.IsNullOrWhiteSpace(details) ? original : original.TrimEnd() + "\n\n" + details.TrimEnd();
        internal static string Plain(string text) => Regex.Replace(text, "<[^>]*>", "");
        internal static string CloseStyles(string text)
        {
            int depth=0;
            foreach(Match match in Regex.Matches(text,@"<style=[^>]+>|</style>")) depth+=match.Value=="</style>"?-1:1;
            return depth>0 ? text+string.Concat(Enumerable.Repeat("</style>",depth)) : text;
        }
        internal static string WithoutProc(string text) => string.Join("\n", text.Split('\n').Where(s => !s.StartsWith("Proc Coefficient:", StringComparison.Ordinal)));
    }
}

