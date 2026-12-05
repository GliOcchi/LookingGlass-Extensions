using System;

namespace LookingGlassExtensions
{
    internal static class HunkItemRules
    {
        internal const string Heading = "<style=cIsUtility>HUNK Bonus</style>";
        private const string FakeAmmo = "\n<style=cStack>Fake Ammo is spent before real ammo and is lost on reload or weapon swap.</style>";
        internal static string Render(string id, int copies, bool greenAlienHead)
        {
            int n = Math.Max(1, copies);
            string text;
            switch (id)
            {
                case "SecondarySkillMagazine":
                    text = "Successful reload: gain " + Display.Utility(n + " Fake Ammo") + " (+1 per copy)." +
                        "\n<style=cStack>Infinite-reserve magazine reloads bypass this bonus.</style>" + FakeAmmo; break;
                case "Bandolier":
                    text = "Ammo packs refill the current magazine with " + Display.Utility("Fake Ammo") + ", up to its capacity." + FakeAmmo; break;
                case "AlienHead":
                    text = "Ammo pickups add " + Display.Utility("+" + Display.N(n * (greenAlienHead ? 10 : 25)) + "% of the base ammo pickup") +
                        " (" + (greenAlienHead ? "+10% per copy; Green Alien Head" : "+25% per copy") + ")."; break;
                case "KillEliteFrenzy":
                    text = "While Brainstalks is active, " + Display.Utility("gunfire consumes no ammo") + "."; break;
                case "EquipmentMagazineVoid":
                    text = "On weapon swap: gain " + Display.Utility(n + " Fake Ammo") + " (+1 per copy)." + FakeAmmo; break;
                case "LunarBadLuck":
                    text = "Magazine capacity: " + Display.Utility("×" + (1L + n)) + " (+1× base capacity per copy). " +
                        "Ammo consumption is unchanged."; break;
                default: return "";
            }
            return Heading + "\n" + text;
        }
        internal static string Append(string original, string note)
        {
            if (string.IsNullOrEmpty(note) || original.Contains(Heading)) return original;
            bool sized = original.EndsWith("</size>", StringComparison.Ordinal);
            return Display.Append(sized ? original.Substring(0, original.Length - 7) : original, note) + (sized ? "</size>" : "");
        }
    }
}
