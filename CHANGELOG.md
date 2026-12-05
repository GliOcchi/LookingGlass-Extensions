# Changelog

## 0.4.19

- Add optional Honey 0.3.0, Elementalist 0.1.3 and Ziro 1.0.2 skill descriptions.
- Show compact English Honey stats and passives. Add verified proc and timing details for Elementalist's three fire weapon loadouts.
- Translate Ziro's supported skill names, descriptions and overview into English with live installed balance values.
- Read actual SkillDef charges and recharge metadata. Supply missing uniform proc values to LookingGlass while preserving existing registrations.
- Add installed-survivor numeric-field and text regression checks.


## 0.4.18

- Add combat summaries for the four Forgotten Relics monsters and Starstorm2’s Rushrum.
- Refine Synthetic, Eclipsing, Kinetic, Plated, Veiled and Warped cards. Account for the active Nemesis Spikestrip settings.
- Expand EnemiesPlusPlus descriptions for Lemurians and worms and clarify Lunar Wisp Helfire.

## 0.4.17

- Support the Groove’s Alarm weekday label on Spikestrip 1.2.7.

## 0.4.16

- Add 25 combat and encounter descriptions for base-game, DLC and mod enemies. Log monster identifiers when the card falls back to stats.

## 0.4.15

- Add attack summaries for 26 enemy name tokens across the base game, DLCs and LostInTransitLegacy.

## 0.4.14

- Put monster attacks above a divider and list affixes and buffs below it.
- Add twelve monster attack descriptions, including Blind Pest and Blind Vermin.

## 0.4.13

- Add a configurable aim card linger after losing the target, defaulting to 1.25 seconds.
- Add adjustable crosshair tolerance for visible enemies near the reticle.

## 0.4.12

- Align lowered ping and aim cards by their visible bottom edge in the HUD canvas.
- Describe the Voidtouched hit block and the Gilded gold effect.

## 0.4.11

- Add independent aim and ping settings and an optional lower-center position for enemy cards.
- Describe LostInTransitLegacy Leeching, Frenzying and Volatile elites.

## 0.4.10

- Describe attacks for twelve additional base-game and Survivors of the Void monsters.

## 0.4.9

- Describe the four Starstorm2 super elites, their lightning orb buff, and EnemiesPlusPlus lunar monster attacks. Include the monster token when logging unknown effects.

## 0.4.8

- Put affix names above their descriptions and highlight effect keywords, numbers and percentages. Label attacks separately.

## 0.4.7

- Explain Phenakite decoys and item theft, Starstorm2 Toxic and Empyrean elite powers, and the Stormborn and Toxic poison buffs.
- Add Mother Mushrum and additional EnemiesPlusPlus attack descriptions.

## 0.4.6

- Read the custom config instances used by Nemesis Rising Tides and Nemesis Spikestrip so covered elite descriptions use the actual local rework settings.
- Add Aquamarine, Bismuth, Onyx and Realgar descriptions. Skip unnamed buffs in diagnostic logging.

## 0.4.5

- Add optional local enemy ping cards with portraits, verified elite and buff descriptions, and attack summaries for selected monsters.
- Read the active local Nemesis Spikestrip hit interval for Plated and honor supported Nemesis Rising Tides rework toggles.

## 0.4.4

- Support Quality 0.8.6, including its uncursed health input for Death Mark.
- Restore Groove’s Alarm’s weekday label on Spikestrip 1.2.6 and item totals on Starstorm2Lost 0.1.2.

## 0.4.3

- Support LookingGlass 1.16.4 and target it in the package manifest.
- Support MoreQuality 0.4.2 item and equipment totals. Leave its reworked Hex descriptions to MoreQuality.

## 0.4.2

- Label Groove’s Alarm’s existing stack total with the attribute and weekday synchronized by Spikestrip 1.2.5.

## 0.4.1

- Enable the MoreQuality 0.3.4 and Fortunes From The Scrapyard 1.0.5 integrations while keeping the previous supported versions.
- Verify the installed Starstorm2 0.6.47 package retains plugin metadata 0.6.46.

## 0.4.0

- Add optional Faithful 1.5.13, Classic Items Returns 3.6.17, VanillaVoid 1.7.2, Fortunes From The Scrapyard 1.0.4 and Starstorm2Lost 0.1.0 tooltip rules. Read live configuration, aggregate effective copies once and preserve native prose.
- Add Ethranet Explorer 0.7.4 Clippy absorbed-effect count; retain native Pink roll descriptions and UI.
- Update MoreQuality integration for installed 0.3.3: audit 184 coefficient vectors, half-strength stacking, Hallowed/Hex families, current buffs and stored blood/absorbed damage. Retain legacy 0.1.0 support.
- Read current Spray Can uses, Moonshine stored damage and supported earned buffs; omit unknown state and hypothetical current bonuses. Correct native nonlinear, multiplicative, rounding and slow-conversion details.
- Preserve existing third-party LookingGlass calculators instead of registering duplicates. Require exact audited versions; additionally guard Fortunes by DLL hash because its plugin metadata differs from its package version.
- Cache discovery/accessors, calculate only when tooltips are requested, and avoid empty additional-content hooks. No added per-frame loop or gameplay changes.
- Add installed-DLL schema/coefficient checks and regression cases. Build and offline validation passed; presentation/gameplay/multiplayer remain untested in game.

## 0.3.0

- Add optional MoreQuality 0.1.0 support: 30 Starstorm2 item families and 6 equipment families. Only LookingGlass and BepInEx remain required.
- Aggregate normal/quality item copies once; compute final totals with the actual sum, highest-tier, first-copy, capped and recharge rules. Preserve each hovered description and replace obsolete numerical baselines.
- Read active MoreQuality/Starstorm buffs for current bonuses; handle Sigil's best-team-holder crit and the live Field Accelerator aura. Omit current-state rows in hypothetical previews.
- Append equipment effects through LookingGlass, using each hovered equipment index while preserving native prose and cooldown text.
- Audit StarstormSquared 1.9.1 item changes and support its Reactor armor replacement and Gadget damage-only mode. Retain the 1.9.0 behavior.
- Fix the SS2 numeric-type lookup for Uranium Horseshoe (`UraniumHoreshoe` in the original assembly).
- Cache mappings and numeric accessors; no new Update/FixedUpdate loop or gameplay mutation. Preserve MoreQuality's own buff names and third-party quality calculators.
- Add full MoreQuality coefficient-vector checks against the installed assembly, schema checks and regression cases. Compiled and statically verified; no in-game test of this release.

## 0.2.11

- Fix Quality buff names failing to register in game with FieldAccessException. The SDK publicizes Language.stringsByToken for compilation, but the installed game's field is private.
- Read the table through cached reflection only during language registration/cleanup and write tokens through the game's public SetStringByToken method using LookingGlass's key convention.
- Log the number of newly registered token pairs separately from loaded definitions.
- Add access checks against the actual unmodified RoR2.dll; the 0.2.10 DLL fails the new private-field regression check and the corrected DLL passes. Keep existing registration, language-reload and ownership-preservation behavior.

## 0.2.10

- Supply readable English names and concise descriptions for all 135 public quality-variant/standalone buff definitions in Quality 0.8.5, registering available buffs through LookingGlass's language API.
- Include the quality tier in variant names, for example `Hunter's Harpoon — Momentum (Uncommon)` instead of `bdKillMoveSpeedUncommon`.
- Register on initialization and after language changes. Preserve existing third-party buff translations and remove only still-owned tokens on disposal.
- Respect LookingGlass's Buff Descriptions option; add no buff-icon hook, polling, hidden-buff visibility changes or gameplay changes. Conditional strengths refer to item tooltips rather than assuming a fixed per-stack value.

## 0.2.9

- Suppress obsolete baseline calculation rows already included in audited final family totals: Syringe attack speed, Hoof movement speed, Energy Drink sprint/movement values, Feather jumps, and Pearl health when its Uncommon bonus is present. Apply this to both vanilla and quality tooltips, preserving native item descriptions, preview headings and unrelated calculations.
- Show current stored/active bonuses for 13 Quality effects, including Hunter's Harpoon, Predatory Instincts, Brainstalks, Berzerker's Pauldron, Warbanner, nearby attack-speed kill buffs, Kinetic Dampener charge, Ghor's Tome, Irradiant Pearl luck, Cautious Slug health, Bison Steak, Infusion and Personal Shield Generator.
- Read actual quality buff counts or synchronized master fields instead of inferring progress from inventory quantity. Keep current values separate from per-trigger gains and maximum values.
- Cache only text derived from the complete current-state snapshot; buff, stored-value and active-state changes refresh it on the next tooltip request. Missing body/tracker data omits current rows instead of inventing a value.
- Correct Cautious Slug's earned quality health label to temporary health, matching its damage-consumption mechanic.

## 0.2.8

- Reuse Quality's pure extra-effect text only when all five tier counts, level and bonus-health inputs are identical. Every tooltip still reads current inputs; each family retains only its latest result.
- Share the current request's Quality inventory snapshot with HUNK item-bonus notes, avoiding another five-tier read for the same owner and preview.
- Replace Starstorm numeric field reflection/boxing and concatenated lookup keys with cached compiled live readers. Balance values are read afresh; only accessors are cached.
- Read team totals once per Starstorm team-based tooltip and refresh them on the next request. Combine Quality team snapshots directly and avoid allocating a tier-name array.
- Add dynamic-input, live-field and team-read regression checks plus an isolated, reproducible benchmark. Full LookingGlass tooltip output remains uncached.

## 0.2.7

- Reuse HUNK weapon text with a bounded cache shared by skill/item descriptions. Wheel and full tooltip, with/without proc rows, have separate cached variants.
- Compile weapon input readers at initialization: repeated reads use direct live field/property access instead of reflection lookup/boxing. Input changes refresh cached text immediately; no timer-based expiration or stale window.
- Skip unused original-language resolution for weapon text and remove duplicate description-map lookup.
- Retain LookingGlass configuration entries and its shared proc registry instead of finding them repeatedly; configuration values and registry contents remain live.
- Skip HUNK character/inventory work for unrelated items. Reuse LookingGlass's existing vanilla output when its requested count already matches the combined family count, and avoid extracting unused vanilla stat text.
- Keep dynamic Quality/Starstorm calculations on demand, with no per-frame inventory scan or unbounded tooltip-result cache. Include a reproducible offline text-path benchmark and cache-invalidation regressions.

## 0.2.6

- Keep vanilla items' original LookingGlass descriptions, calculation layout and pickup-preview headings, then append combined Quality calculations.
- Keep each quality variant's own native description instead of replacing every family member with the highest tier's description.
- Retain aggregate family counts and highest-tier mechanics, without duplicating vanilla base-stat rows. Items with no quality copies keep the original tooltip unchanged.
- Replace the ambiguous "before Quality" heading with "Base stats — all copies" on variant tooltips.

## 0.2.5

- Fix Quality Mocha's misleading pair of bonus rows. It now shows one combined bonus to attack speed OR movement speed, whichever relative-to-base multiplier is lower. Sprint is excluded and ties favor movement speed, matching Quality's two-pass stat calculation.

## 0.2.4

- Append English HUNK-only bonus notes to Backup Magazine, Bandolier, Alien Head, Brainstalks, Lysate Cell and Purity item tooltips.
- Select survivor context from the tooltip's supplied owner, or the local active body for Command previews without an owner. Other survivors retain their original result.
- Show stacking fake ammo, additive Alien Head pickup bonuses (including Green Alien Head), and Purity's `1 + copies` magazine multiplier. Explain how Fake Ammo works.
- Follow HUNK 1.5.3's full-magazine Bandolier refill rather than older half-magazine prose. Preserve LookingGlass calculations, preview text and font sizing.
## 0.2.3

- Show weapon stats in the weapon wheel again, omitting only the attachment section there. Inventory and loadout tooltips retain their complete descriptions and attachment notes.

## 0.2.2

- Preserve native short skill text in the weapon wheel's fixed-size center, preventing detailed tooltip text from overlapping its name, ammo and bars.
- Extend audited HUNK weapon stats and attachment notes to weapon item descriptions, including inventory/scoreboard and pickup tooltips. These use different tokens from the firing skills.
- Reuse the existing renderer without adding another hover hook, changing ItemDefs or multiplying weapon stats by item count. Cosmetic knife descriptions remain original.

## 0.2.1

- Preserve original English HUNK descriptions for cosmetic knife selections, without additional stat rows. Knife attack skill details remain available.

## 0.2.0

- Rename the combined addon to LookingGlass Extensions.
- Replace verbose Portuguese HUNK prose with compact English, color-coded stats and attachment rows.
- Preserve original skill tokens for loadout/Misc and Skills compatibility.
- Add ATM-4, rocket launcher, more weapon profiles, knife differences, Mangled and Perfect Dodge details.
- Show reload time and omit uncapped reserves.
- Combine normal and quality variants without double counting, with audited additive, multiplicative and highest-tier effects.
- Add Starstorm2 calculations and detect StarstormSquared's configurable item changes.
- Make all content mods optional; retain only LookingGlass and BepInEx as mandatory dependencies.
- Add version guards, safe tooltip fallback and offline verification. No in-game validation of this combined build yet.
