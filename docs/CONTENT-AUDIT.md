# Installed content audit — 0.4.0

Audit date: 2026-11-02. Evidence is the actual installed Solo-profile DLLs, inspected using ILSpy/Mono.Cecil without loading plugins or running the game. Public pages can lag installed releases: the retrieved MoreQuality page reports 0.3.1 and Faithful page 1.5.12, whereas installed manifests/plugin metadata report 0.3.3 and 1.5.13. This release targets the installed binaries; it does not download, downgrade or replace those mods.

Primary project pages: [MoreQuality](https://github.com/rewouh/ror2-more-quality), [Faithful](https://github.com/Matt-Wild/faithful), [LookingGlass](https://github.com/Wet-Boys/LookingGlass). Native implementation, not promotional prose alone, determines the numbers.

## Coverage and ownership

| Installed content | Audited version | Action |
| --- | --- | --- |
| Faithful | 1.5.13 | 19 item rules, including native Quality values and supported current buffs |
| Classic Items Returns | 3.6.17 | 28 item and 5 equipment rules, live config, including alternate variants |
| VanillaVoid | 1.7.2 | 15 item/state rules, configured modes, relative drop weights |
| Fortunes From The Scrapyard | package 1.0.4, plugin 1.0.0 | 12 item/state and 2 equipment rules; exact DLL hash required |
| Starstorm2Lost | 0.1.0 | 11 item and 3 equipment rules |
| Ethranet Explorer | 0.7.4 | Clippy absorbed-effect count; preserve native Pink rolled effects and Portable Computer prose |
| MoreQuality | 0.3.3 | 30 SS2 item families, 27 Hallowed/Hex catalog identities (25 pickups and 2 transformed states), 6 equipment families |
| Lost in Transit | 1.1.4 | Preserve native LookingGlass registrations |
| Spikestrip 2 | 1.2.5 | Preserve native item/equipment LookingGlass registrations |
| Forgotten Relics | 1.2.1 | Preserve native LookingGlass registration |
| ZetAspects | 2.11.3 | Preserve native dynamic aspect calculations, including external aspects |
| Rising Tides | 1.2.4 | Aspect ownership remains with ZetAspects; helper clone item is not a new ordinary pickup |
| Inferno / Red Alert | 1.8.1 / 3.3.10 | Helper items are not ordinary collectible-item integrations |

Counts include consumed identities; they do not imply every rule is an obtainable passive. Only actual registered non-null catalog entries are mapped. User-disabled content stays disabled. Fortunes' unused Rough Reception catalog field has no active item implementation in the inspected DLL and receives no fabricated calculation. Ethranet's generated Pink effects are not ordinary one-ItemDef-per-roll stacks.

Legacy HUNK 1.5.3, Quality 0.8.5, SS2 0.6.46, MoreQuality 0.1.0 and Squared 1.9.0/1.9.1 integrations remain. The modern MoreQuality module requires the audited SS2/Quality versions and a compatible Squared state; unknown versions retain native text. None of these optional content mods becomes a hard dependency.

## Formula and display decisions

- Keep each hovered native description. Append one compact English numerical section, respecting the font wrapper. Existing native LookingGlass calculators take precedence. No new ItemStats API registrations compete with them.
- Family counts use the existing effective-count snapshot, subtracting quality variants from the base effective total to prevent double counting. Faithful reads its own first/extra-per-tier values. Other supported content reads its effective-copy mechanics, without assuming that generic Quality adds an unrelated bonus.
- MoreQuality 0.3.3's 184 four-tier vectors come from its actual static initializers. Highest, sum, half-strength extra-copy, multiplier-offset and first-plus-extra operations are distinct. Integer counts use the inspected truncation/rounding/ceiling behavior. The original 0.1.0 path remains separate.
- HC/Hex rows are Quality contributions or overrides, with native base prose retained. They are not a full reconstruction of all Hallowed base stats. Curse is explicitly a curse coefficient, not a health-loss percentage. Fire/trail rows are spawn damage coefficients rather than an unverified prefab DPS.
- Conditional/shared effects are identified. MoreQuality shared world effects select the highest-quality player holder; Core and Sigil use their inspected holder-selection rules. Actual local current buffs are separate from possible/configured strengths.
- Field/quake slow markers feed the game's additive slow denominator: marker/(100+marker), capped as in the source. They are not a direct percentage reduction. Earthbound per-jump values scale with the quality-copy count as in its native implementation.
- Faithful's Umbrella uses its nonlinear radius formula and qualifying live Player-team count. Greaves and Longshot use their native multiplicative rules. Timepiece multiplies added duration by native quality amplification.
- Spray Can maximum uses scale by copies; remaining uses come from its current component. Moonshine reads current stored damage. Missing components and pickup previews omit these current rows. Configuration values remain live; only accessors/discovery are cached.
- Clockwork's item mode reports the current holder's reward at an eligible stage, not a universal team reward. Other director-credit modes describe native parameters and stage context. Crystal Lotus states its highest-holder selection. VoidShell lists relative weights normalized over available pools, not misleading independent chances.
- Counterfeit Currency reads the native team count for its penalty. Target-dependent damage, debuff state, difficulty-scaled gold and stage resources are not replaced with invented fixed totals. Probabilities are nominal unless explicitly stated; not every source roll is attack-proc/luck adjusted in the same way.

## Efficiency and compatibility

Reflection discovery occurs once after catalogs are available. Numeric readers are compiled/cached while values stay live. Ordinary hover paths use indexed lookups and the existing family snapshot. Team enumeration is limited to rules that actually use a team/holder effect. Component reads only occur for the matching Spray Can/Moonshine tooltip. Fortunes hashing occurs once during setup. No new Update/FixedUpdate handler, timer or world scan is installed. Full dynamic strings are not cached across changing body/config state. No new runtime CPU benchmark is claimed for these modules.

All changes are display-only. This task changed no installed Solo DLL/config, mod enablement, saves or OmniSprint files. The ZIP contains only this addon's DLL, source and documentation; inspected upstream DLLs/decompiled trees are excluded.

## Reproduce

Use .NET SDK 8 and the locked dependencies. Put the audited LookingGlass 1.16.3 DLL in a local reference directory; the extended historical schema checks also require HUNK, Quality, SS2 and Squared DLLs. Do not redistribute these dependencies inside this addon.

```powershell
./Build.ps1 -ReferenceDirectory C:/local/refs -OutputDirectory C:/local/output
./Verify.ps1 -NoRestore -ReferenceDirectory C:/local/refs `
  -QualityItemsSource C:/local/Quality/ItemQualities/Assets/ItemQualities/Scripts/Items `
  -GameAssembly 'C:/local/game/Risk of Rain 2_Data/Managed/RoR2.dll' `
  -InstalledPluginsDirectory C:/local/profile/BepInEx/plugins
```

The installed-content audit expects the package-folder names and binaries listed above, including MoreQuality 0.3.3. It checks native numeric property/field paths, discovery registries, component fields and every one of the 184 vectors. `-MoreQualityAssembly` remains the historical binary-audit switch for **0.1.0**, not 0.3.3. Without local upstream evidence, run `./Verify.ps1` for the pure regression checks; this is a smaller verification scope.

Validation: addon and verification projects compile with zero errors. Full focused run passed 3,340 regression/source/schema/no-gameplay-write checks, 29 field-access checks against the actual unmodified game assembly, and 1,385 installed-content schema/coefficient checks. Three NU1900 warnings per project report unreachable package-vulnerability feeds; cached locked packages were used, and an online vulnerability audit did not complete. Package structure is checked by Build.ps1 (manifest, icon, single DLL, excluded upstream/intermediate files).

**No in-game, UI-layout, performance or multiplayer test was performed for 0.4.0.** Offline metadata/schema checks do not prove runtime reflection initialization or presentation. Replace the previous addon through the mod manager and restart before live testing.

## Inspected DLL SHA-256

```text
Faithful.dll F3D5B4634EDF56E387806CA8CA5B041725700F6ECA3FCA869014B4E77E4098D2
ClassicItemsReturns.dll 3A745092BC112C8A3096E002067BAF8D8DD2D2E26006B626788D31153E8BF62C
vanillaVoid.dll 13128B7489D1A3C1863BA9069D8409A9B9DCC812EADAD155A34631831CFFA665
FortunesFromTheScrapyard.dll 29853B4C3286DF6C5B43AAB78D081136054AB0707A7DCACA225DFD4FFF287ED9
Starstorm2Lost.dll E1FABB06F21B9655E95FB9C025A9F76C0D302F3863CD397C36A873DE8C249F71
MoreQuality.dll 48ED6C42360E9AF57387E6F6753E171905778704E0E6EF164A1CB38B05933C17
EthranetExplorer.dll 11D57371D36FC990462FA6D0F2C12AC67F0C663BCB71D9B3B420517693E5E4CD
```
