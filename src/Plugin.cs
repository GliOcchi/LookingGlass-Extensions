using System;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using RoR2;

namespace LookingGlassExtensions
{
    [BepInPlugin(Guid, "LookingGlass Extensions", "0.4.19")]
    [BepInDependency(Glass)]
    [BepInDependency(SurvivorSkillModule.Honey, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(SurvivorSkillModule.Elementalist, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(SurvivorSkillModule.Zero, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(ItemModule.Spikestrip, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(Hunk, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(Quality, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(Starstorm, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(Squared, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(MoreQuality, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(AdditionalItemsAdapter.Faithful, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(AdditionalItemsAdapter.Classic, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(AdditionalItemsAdapter.Void, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(AdditionalItemsAdapter.Fortunes, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(AdditionalItemsAdapter.Lost, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(AdditionalItemsAdapter.Ethranet, BepInDependency.DependencyFlags.SoftDependency)]
    public sealed class Plugin : BaseUnityPlugin
    {
        public const string Guid = "community.lookingglassextensions";
        internal const string Glass = "droppod.lookingglass", Hunk = "com.rob.Hunk", Quality = "com.Gorakh.ItemQualities", Starstorm = "com.TeamMoonstorm.Starstorm2", Squared = "Lordryn.StarstormSquared";
        internal const string MoreQuality = "com.rewouh.MoreQuality";
        internal static Plugin Instance;
        internal ConfigEntry<bool> HunkEnabled, ItemEnabled, AttachmentNotes;
        internal ConfigEntry<bool> SurvivorDetails;
        private SurvivorSkillModule survivorSkills;
        private HunkModule hunk;
        private ItemModule items;
        private QualityBuffModule buffNames;
        private EnemyPingModule enemyPing;
        internal ConfigEntry<bool> EnemyPingEnabled, EnemyAimEnabled, EnemyCardLower;
        internal ConfigEntry<float> EnemyAimLinger, EnemyAimTolerance;
        private void Awake()
        {
            Instance = this;
            SurvivorDetails = Config.Bind("Display", "Additional survivor details", true, "English Honey, Elementalist and Ziro skill descriptions with verified statistics.");
            HunkEnabled = Config.Bind("Display", "HUNK details", true, "Compact English HUNK weapon, skill and tool descriptions, plus HUNK-only item bonus notes.");
            ItemEnabled = Config.Bind("Display", "Item calculations", true, "Quality and Starstorm2 calculations through LookingGlass.");
            AttachmentNotes = Config.Bind("Display", "Weapon attachment notes", true, "Show an organized, color-coded attachment list below base weapon stats.");
            EnemyPingEnabled = Config.Bind("Display", "Enemy details on ping", true, "Show a local notification with the pinged enemy's known abilities and modifiers.");
            EnemyAimEnabled = Config.Bind("Display", "Enemy details on aim", false, "Show a card while aiming at a hostile monster.");
            EnemyAimLinger = Config.Bind("Display", "Enemy aim linger seconds", 1.25f,
                new ConfigDescription("Seconds to keep the enemy card visible after looking away. Set to zero to hide immediately.",
                    new AcceptableValueRange<float>(0f, 5f)));
            EnemyAimTolerance = Config.Bind("Display", "Enemy aim tolerance degrees", 2.5f,
                new ConfigDescription("Search around the crosshair when no enemy is hit directly. Set to zero for exact aim.",
                    new AcceptableValueRange<float>(0f, 6f)));
            EnemyCardLower = Config.Bind("Display", "Lower enemy card", false, "Move enemy cards toward the bottom center of the HUD.");
            RoR2Application.onLoad += Install;
        }
        private void Install()
        {
            if (!Chainloader.PluginInfos.TryGetValue(Glass, out var glass)) return;
            if (glass.Metadata.Version.ToString() is not ("1.16.3" or "1.16.4"))
            {
                Warn("LookingGlass " + glass.Metadata.Version + " has not been audited.");
                return;
            }
            if (Supported(Hunk, "1.5.3"))
            {
                if (Chainloader.PluginInfos.ContainsKey("community.hunkloadoutdetails"))
                    Warn("Remove the old HUNK Loadout Details package and restart to enable the HUNK module. Item integration remains available.");
                else
                    try { hunk = new HunkModule(); hunk.Install(); } catch (Exception e) { hunk?.Dispose(); Warn("HUNK module disabled: " + e); }
            }
            try { survivorSkills = new SurvivorSkillModule(); survivorSkills.Install(); } catch (Exception e) { survivorSkills?.Dispose(); Warn("Additional survivor descriptions disabled: " + e); }
            try { items = new ItemModule(); items.Install(); } catch (Exception e) { items?.Dispose(); Warn("Item module disabled: " + e); }
            try { enemyPing = new EnemyPingModule(); enemyPing.Install(); } catch (Exception e) { enemyPing?.Dispose(); Warn("Enemy ping cards disabled: " + e); }
            if(Supported(Quality,"0.8.5", "0.8.6"))
                try { buffNames=new QualityBuffModule(); buffNames.Install(); } catch(Exception e) { buffNames?.Dispose(); Warn("Quality buff names disabled: "+e); }
        }
        internal static bool Supported(string guid, params string[] versions)
        {
            if (!Chainloader.PluginInfos.TryGetValue(guid, out var plugin)) return false;
            if (Array.IndexOf(versions, plugin.Metadata.Version.ToString()) >= 0) return true;
            Warn(guid + " " + plugin.Metadata.Version + " has not been audited; integration requires " + string.Join(" or ", versions) + ".");
            return false;
        }
        internal static bool SquaredSupported()
        {
            if (!Chainloader.PluginInfos.TryGetValue(Squared,out var plugin)) return true;
            string version=plugin.Metadata.Version.ToString();
            if(version=="1.9.0" || version=="1.9.1")return true;
            Warn(Squared+" "+version+" has not been audited; integration requires 1.9.0 or 1.9.1.");
            return false;
        }
        internal static void LogInfo(string message) => Instance.Logger.LogInfo(message);
        internal static void Warn(string message) => Instance.Logger.LogWarning(message);
        private void OnDestroy() { RoR2Application.onLoad -= Install; survivorSkills?.Dispose(); enemyPing?.Dispose(); buffNames?.Dispose(); items?.Dispose(); hunk?.Dispose(); }
    }
}

