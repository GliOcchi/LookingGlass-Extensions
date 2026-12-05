using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using LookingGlass.ItemStatsNameSpace;
using MonoMod.RuntimeDetour;
using RoR2;

namespace LookingGlassExtensions
{
    internal sealed class ItemModule : IDisposable
    {
        internal const string Spikestrip = "com.groovesalad.GrooveSaladSpikestripContent";
        private FieldInfo calendarDay;
        private Hook hook;
        private QualityAdapter quality;
        private StarstormAdapter starstorm;
        private MoreQualityAdapter moreQuality;
        private More033Adapter modernMore;
        private AdditionalItemsAdapter additional;
        private Hook equipmentHook;
        private bool hunkBonuses;
        private BodyIndex hunkBodyIndex;
        private ConfigEntry<bool> itemCalculations;
        private bool greenAlienHead;
        private readonly HashSet<string> warned = new HashSet<string>();
        internal void Install()
        {
            hunkBonuses = Plugin.Supported(Plugin.Hunk, "1.5.3");
            hunkBodyIndex = hunkBonuses ? BodyCatalog.FindBodyIndex("RobHunkBody") : BodyIndex.None;
            greenAlienHead = Chainloader.PluginInfos.ContainsKey("com.Borbo.GreenAlienHead");
            Chainloader.PluginInfos[Plugin.Glass].Instance.Config.TryGetEntry<bool>(new ConfigDefinition("Misc", "Item Stats Calculations"), out itemCalculations);
            if (Plugin.Supported(Plugin.Quality, "0.8.5", "0.8.6")) quality = new QualityAdapter();
            bool squaredSafe = Plugin.SquaredSupported();
            if (squaredSafe && Plugin.Supported(Plugin.Starstorm, "0.6.46")) starstorm = new StarstormAdapter();
            if(quality!=null && starstorm!=null && Chainloader.PluginInfos.TryGetValue(Plugin.MoreQuality,out var morePlugin))
            {
                try
                {
                    if(morePlugin.Metadata.Version.ToString() is "0.3.3" or "0.3.4" or "0.4.2")modernMore=new More033Adapter(starstorm);
                    else if(Plugin.Supported(Plugin.MoreQuality,"0.1.0"))moreQuality=new MoreQualityAdapter(starstorm);
                }
                catch(Exception ex) { Plugin.Warn("MoreQuality integration unavailable: "+ex); }
            }
            if(Chainloader.PluginInfos.ContainsKey(Plugin.MoreQuality) && moreQuality==null && modernMore==null)
            {
                starstorm=null;
                Plugin.Warn("MoreQuality is present but its integration is unavailable; native Starstorm tooltips are preserved to avoid incomplete totals.");
            }
            try { additional=new AdditionalItemsAdapter(); if(!additional.HasEntries)additional=null; } catch(Exception ex) { Plugin.Warn("Additional item integrations unavailable: "+ex); }
            if (Plugin.Supported(Spikestrip, "1.2.5", "1.2.6", "1.2.7"))
            {
                var assembly = Chainloader.PluginInfos[Spikestrip].Instance.GetType().Assembly;
                calendarDay = assembly.GetType("GrooveSaladSpikestripContent.Content.Calendar+SyncedCalendarBehaviour")
                    ?.GetField("networkedCurrentDay", BindingFlags.Public | BindingFlags.Instance);
            }
            if (quality == null && starstorm == null && !hunkBonuses && additional == null && calendarDay == null) return;
            var type = Chainloader.PluginInfos[Plugin.Glass].Instance.GetType().Assembly.GetType("LookingGlass.ItemStatsNameSpace.ItemStats", true);
            hook = new Hook(type.GetMethod("GetItemDescription", BindingFlags.Public | BindingFlags.Static),
                typeof(ItemModule).GetMethod(nameof(Describe), BindingFlags.NonPublic | BindingFlags.Instance), this);
            if(moreQuality!=null || modernMore!=null || additional!=null)
                equipmentHook=new Hook(type.GetMethod("GetEquipmentExtras",BindingFlags.Public|BindingFlags.Static),
                    typeof(ItemModule).GetMethod(nameof(EquipmentExtras),BindingFlags.NonPublic|BindingFlags.Instance),this);
            Plugin.LogInfo("Item tooltip integration installed (on demand; no Update scan).");
        }
        private delegate string GetDescription(ItemDef item, int count, CharacterMaster master, bool next, bool force);
        private string Describe(GetDescription orig, ItemDef item, int count, CharacterMaster master, bool next, bool force)
        {
            QualityRead read=default;
            string result = DescribeCore(orig, item, count, master, next, force,ref read);
            if (!hunkBonuses || !Plugin.Instance.HunkEnabled.Value || !item || hunkBodyIndex == BodyIndex.None) return result;
            try
            {
                ItemDef baseItem = item;
                QualityGroup group = null;
                if (quality != null && quality.TryGet(item.itemIndex, out group)) baseItem = ItemCatalog.GetItemDef(group.Indices[0]);
                string id = baseItem == RoR2Content.Items.SecondarySkillMagazine ? "SecondarySkillMagazine" :
                    baseItem == RoR2Content.Items.Bandolier ? "Bandolier" :
                    baseItem == RoR2Content.Items.AlienHead ? "AlienHead" :
                    baseItem == RoR2Content.Items.KillEliteFrenzy ? "KillEliteFrenzy" :
                    baseItem == DLC1Content.Items.EquipmentMagazineVoid ? "EquipmentMagazineVoid" :
                    baseItem == RoR2Content.Items.LunarBadLuck ? "LunarBadLuck" : "";
                if (id.Length == 0) return result;
                // Scoreboard tooltips use their supplied owner, never the local player's survivor.
                // LookingGlass's Command previews pass no master, so use the current local body there.
                var body = master ? master.GetBody() : LocalUserManager.GetFirstLocalUser()?.cachedBody;
                if (!body || body.bodyIndex != hunkBodyIndex) return result;
                int copies = Math.Max(0, count) + (next ? 1 : 0);
                if (group != null && body.inventory)
                {
                    copies = read.Group==group && ReferenceEquals(read.Inventory,body.inventory) ? read.Counts.Total :
                        group.Snapshot(body.inventory, item.itemIndex, count).Total + (next ? 1 : 0);
                }
                return HunkItemRules.Append(result, HunkItemRules.Render(id, copies, greenAlienHead));
            }
            catch (Exception ex)
            {
                if (warned.Add("HUNK:" + item.name)) Plugin.Warn("HUNK item note fallback for " + item.name + ": " + ex);
                return result;
            }
        }
        private string DescribeCalendar(string tooltip, CharacterMaster master)
        {
            const string nativeLabel = "Daily Bonus:";
            if (!master || tooltip.IndexOf(nativeLabel, StringComparison.Ordinal) < 0) return tooltip;
            var body = master.GetBody();
            if (!body) return tooltip;
            var calendar = body.GetComponent(calendarDay.DeclaringType);
            if (!calendar || !(calendarDay.GetValue(calendar) is DayOfWeek day)) return tooltip;
            string stat = day switch
            {
                DayOfWeek.Monday => "Jump Power",
                DayOfWeek.Tuesday => "Inflicted DoT Duration",
                DayOfWeek.Wednesday => "Movement Speed",
                DayOfWeek.Thursday => "Armor",
                DayOfWeek.Friday => "Damage",
                DayOfWeek.Saturday => "Regeneration",
                DayOfWeek.Sunday => "Attack Speed",
                _ => null
            };
            return stat == null ? tooltip : tooltip.Replace(nativeLabel, stat + " (" + day + "):");
        }

        private string DescribeCore(GetDescription orig, ItemDef item, int count, CharacterMaster master, bool next, bool force,ref QualityRead read)
        {
            string fallback = orig(item, count, master, next, force);
            if (!item || !Plugin.Instance.ItemEnabled.Value || !CalculationsEnabled()) return fallback;
            try
            {
                if (calendarDay != null && item.nameToken == "ITEM_CALENDAR_NAME")
                    return DescribeCalendar(fallback, master);
                if(modernMore!=null && modernMore.TryDescribe(item,count,master,next,fallback,out var modern))return modern;
                if(moreQuality!=null && moreQuality.TryDescribe(item,count,master,next,fallback,out var more))return more;
                if(additional!=null && additional.TryDescribe(item,count,master,next,fallback,out var added))return added;
                if (quality != null && quality.TryGet(item.itemIndex, out var group))
                {
                    if (!master || !master.inventory) return fallback;
                    // Respect a dedicated integration registered by another mod for the quality variant.
                    if (group.Tier(item.itemIndex) > 0 && ItemDefinitions.allItemDefinitions.ContainsKey((int)item.itemIndex)) return fallback;
                    var counts = group.Snapshot(master ? master.inventory : null, item.itemIndex, count);
                    if (next) counts = counts.Add(group.Tier(item.itemIndex), 1);
                    read=new QualityRead { Group=group, Inventory=master.inventory, Counts=counts };
                    if (counts.QualityTotal == 0) return fallback;
                    bool vanilla = group.Tier(item.itemIndex) == 0;
                    var baseItem = ItemCatalog.GetItemDef(group.Indices[0]);
                    // Preserve LookingGlass's native preview behavior for vanilla items while
                    // giving its existing calculators the full effective family count.
                    string baseFull = vanilla ? (counts.Total - (next ? 1 : 0) == count ? fallback : orig(baseItem, counts.Total - (next ? 1 : 0), master, next, force)) :
                        orig(baseItem, counts.Total, master, false, false);
                    string baseStats = vanilla ? "" : ExtractStats(baseFull, Language.GetString(baseItem.descriptionToken));
                    var body = master ? master.GetBody() : null;
                    bool useUncursedHealth = group.Id == "DeathMark" &&
                        Chainloader.PluginInfos[Plugin.Quality].Metadata.Version.ToString() == "0.8.6";
                    double bonusHealth = body
                        ? (useUncursedHealth ? body.maxBonusHealth : body.maxHealth) -
                            (body.baseMaxHealth + body.levelMaxHealth * Math.Max(0, body.level - 1))
                        : 0;
                    var effectCounts = counts;
                    if (group.Id == "ExtraShrineItem")
                    {
                        effectCounts = new QCounts();
                        foreach (var teammate in CharacterMaster.readOnlyInstancesList)
                        {
                            if (!teammate || teammate.teamIndex != master.teamIndex || !teammate.inventory) continue;
                            var teammateBody = teammate.GetBody();
                            if (!teammateBody || !teammateBody.healthComponent || !teammateBody.healthComponent.alive ||
                                !teammate.playerCharacterMasterController || !teammate.playerCharacterMasterController.isConnected) continue;
                            var snapshot = group.Snapshot(teammate.inventory, item.itemIndex, 0);
                            effectCounts = effectCounts.Combine(snapshot);
                        }
                        if (next) effectCounts = effectCounts.Add(group.Tier(item.itemIndex),1);
                    }
                    string extra = group.Effects.Render(effectCounts, body ? body.level : 1, bonusHealth);
                    string current = quality.Current?.Render(group.Id,counts,body,master);
                    if(!string.IsNullOrEmpty(current)) extra=current+extra;
                    return QualityPresentation.Compose(vanilla, vanilla ? baseFull : fallback,
                        Language.GetString(item.descriptionToken), baseStats, counts, next, extra,group.Id);
                }
                if (starstorm != null && starstorm.TryDescribe(item, master, count, next, out string stats))
                {
                    // Our complete summary replaces any stale LG calculation for these explicitly supported items.
                    string description = Language.GetString(item.descriptionToken,"en");
                    return SizeLike(fallback, Display.Append(description, (next ? "<style=cIsUtility>After this pickup</style>\n" : "") + stats));
                }
            }
            catch (Exception ex)
            {
                if (warned.Add(item.name)) Plugin.Warn("Item tooltip fallback for " + item.name + ": " + ex);
            }
            return fallback;
        }
        internal static string ExtractStats(string full, string description)
        {
            int index = full.IndexOf(description, StringComparison.Ordinal);
            if (index < 0) return "";
            string text = full.Substring(index + description.Length);
            if (text.EndsWith("</size>", StringComparison.Ordinal)) text = text.Substring(0, text.Length - 7);
            return text.TrimEnd();
        }
        private static string SizeLike(string original, string text)
        {
            if (!original.StartsWith("<size=", StringComparison.Ordinal)) return text;
            int end = original.IndexOf('>');
            return end < 0 ? text : original.Substring(0, end + 1) + text + "</size>";
        }
        private bool CalculationsEnabled() => itemCalculations != null && itemCalculations.Value;
        private struct QualityRead { internal QualityGroup Group; internal Inventory Inventory; internal QCounts Counts; }
        private delegate string GetEquipmentExtras(CharacterMaster master,EquipmentIndex index);
        private string EquipmentExtras(GetEquipmentExtras orig,CharacterMaster master,EquipmentIndex index)
        {
            string original=orig(master,index);
            if(!Plugin.Instance.ItemEnabled.Value || !CalculationsEnabled())return original;
            try
            {
                string text=modernMore?.EquipmentExtras(index,original)??moreQuality?.EquipmentExtras(master,index,original)??original;
                return additional?.EquipmentExtras(master,index,text)??text;
            }
            catch(Exception ex) { if(warned.Add("MoreQualityEquipment"))Plugin.Warn("MoreQuality equipment fallback: "+ex);return original; }
        }
        public void Dispose() { equipmentHook?.Dispose(); hook?.Dispose(); }
    }

    internal sealed class QualityAdapter
    {
        internal readonly QualityCurrentAdapter Current;
        private readonly Dictionary<ItemIndex, QualityGroup> groups = new Dictionary<ItemIndex, QualityGroup>();
        internal QualityAdapter()
        {
            var asm = Chainloader.PluginInfos[Plugin.Quality].Instance.GetType().Assembly;
            var fields = asm.GetType("ItemQualities.ItemQualitiesContent+ItemQualityGroups", true).GetFields(BindingFlags.Public | BindingFlags.Static);
            foreach (var field in fields)
            {
                if (field.FieldType.FullName != "ItemQualities.ItemQualityGroup") continue;
                object group = field.GetValue(null);
                if (group == null) continue;
                var t = group.GetType();
                var indices = new[] { (ItemIndex)t.GetField("BaseItemIndex").GetValue(group),
                    (ItemIndex)t.GetProperty("UncommonItemIndex").GetValue(group), (ItemIndex)t.GetProperty("RareItemIndex").GetValue(group),
                    (ItemIndex)t.GetProperty("EpicItemIndex").GetValue(group), (ItemIndex)t.GetProperty("LegendaryItemIndex").GetValue(group) };
                if (indices[0] == ItemIndex.None) continue;
                var entry = new QualityGroup(field.Name, indices);
                foreach (var index in indices) if (index != ItemIndex.None) groups[index] = entry;
            }
            Plugin.LogInfo("Quality: " + groups.Count + " item indices mapped to their families.");
            try { Current=new QualityCurrentAdapter(asm); }
            catch(Exception ex) { Plugin.Warn("Current Quality bonus rows unavailable; ordinary calculations remain enabled: "+ex); }
        }
        internal bool TryGet(ItemIndex index, out QualityGroup group) => groups.TryGetValue(index, out group);
    }
    internal sealed class QualityGroup
    {
        internal readonly string Id;
        internal readonly ItemIndex[] Indices;
        internal readonly QualityEffectsCache Effects;
        internal QualityGroup(string id, ItemIndex[] indices) { Id = id; Indices = indices; Effects=new QualityEffectsCache(id); }
        internal int Tier(ItemIndex item) => Array.IndexOf(Indices, item);
        internal QCounts Snapshot(Inventory inventory, ItemIndex hovered, int fallbackCount)
        {
            if (!inventory) return new QCounts().Add(Tier(hovered), Math.Max(0, fallbackCount));
            int u = Count(inventory, 1), r = Count(inventory, 2), e = Count(inventory, 3), l = Count(inventory, 4);
            // Quality already adds variant counts to the effective base count. Subtract before reconstructing.
            int b = Math.Max(0, inventory.GetItemCountEffective(Indices[0]) - u - r - e - l);
            return new QCounts(b, u, r, e, l);
        }
        private int Count(Inventory inv, int tier) => Indices[tier] == ItemIndex.None ? 0 : inv.GetItemCountEffective(Indices[tier]);
    }
}



