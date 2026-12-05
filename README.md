# LookingGlass Extensions

Compact English HUNK descriptions and additional item calculations through LookingGlass. Display only: no damage, cooldown, inventory, skill assignment or other gameplay changes.

## Enemy details on ping

Ping a hostile monster to show its name, portrait and up to five entries for known modifiers, buffs or attacks in the local notification feed. Monster attacks appear first. A divider separates the attack summary from affixes and buffs. Numbers, percentages and effect keywords use distinct colors. SevenUI can style the native card when present. Toggle **Display / Enemy details on ping** in the plugin configuration. Enable **Enemy details on aim** to show a card while aiming at a hostile target. Both triggers can be enabled independently. **Enemy aim linger seconds** keeps the last aim card visible after looking away (default 1.25 seconds, range 0 to 5). **Enemy aim tolerance degrees** checks a small area around the crosshair (default 2.5 degrees, range 0 to 6). **Lower enemy card** shifts both cards toward the bottom center. Aim cards yield to native notifications.

Coverage includes vanilla and DLC elites, selected vanilla monsters, Spikestrip and Nemesis Spikestrip, Rising Tides and Nemesis Rising Tides, Starstorm2 and Starstorm2Lost, Fortunes, and the EnemiesPlusPlus Beetle changes. The card reads known LookingGlass buff descriptions and available skill descriptions for other content. Elite effects without reliable descriptions are identified by name when available. Unknown buff IDs are logged once per session.

Plated reads the local Nemesis Spikestrip hit interval on each ping. Multiplayer clients may have different configuration values from the host.

## Installation

Install this package with your Risk of Rain 2 mod manager. Only **BepInExPack 5.4.2113** and **LookingGlass 1.16.4** are required. Install whichever supported content mods you want; absent integrations remain inactive.

**Remove HUNK Loadout Details 0.1.0 before installing this replacement, then restart the game.** If both are present, Extensions skips its HUNK integration to avoid competing descriptions. Item integrations can still run. The old Portuguese configuration is not reused. OmniSprint is unrelated and is not modified.

Audited optional versions:

| Mod | Version |
| --- | --- |
| HUNK (rob) | 1.5.3 |
| Quality (Goorakh) | 0.8.5 / 0.8.6 |
| Spikestrip (Groove’s Alarm) | 1.2.5 / 1.2.6 / 1.2.7 |
| Starstorm2 (TeamMoonstorm) | 0.6.46 and 0.6.47 (both report 0.6.46) |
| MoreQuality (Rewouh) | 0.1.0 / 0.3.3 / 0.3.4 / 0.4.2 |
| Faithful | 1.5.13 |
| Classic Items Returns | 3.6.17 |
| VanillaVoid | 1.7.2 |
| Fortunes From The Scrapyard | 1.0.4 and 1.0.5 packages / 1.0.0 plugin metadata, audited DLL hash |
| Starstorm2Lost | 0.1.0 / 0.1.2 |
| Ethranet Explorer (Clippy count only) | 0.7.4 |
| StarstormSquared (Lordryn) | 1.9.0 / 1.9.1 |

Unsupported versions retain their original text and log a warning. An unknown LookingGlass version disables all integrations. An unknown StarstormSquared version disables Starstorm2 calculations to avoid presenting outdated balance values.

## MoreQuality

MoreQuality 0.4.2 supplies its own Hex descriptions. Extensions adds calculated rows for the supported non-Hex families.

Optional support for MoreQuality 0.1.0 and 0.3.3: 30 Starstorm2 item families and 6 equipment families. Version 0.3.3 also maps 27 Hallowed Concepts catalog identities (25 pickups plus two transformation states). The normal item and its four qualities are counted once as one family. Each hovered item keeps its native description; one combined numerical summary replaces obsolete baseline rows. Fork, for example, includes both ordinary damage and the quality bonus in its final damage row. Sum, highest-quality, first-copy-plus-extra, capped and amplification-reduction rules follow the inspected implementation, not just its prose.

Current rows read actual Blood Rush, bean, Chocolate, Metronome, Reactor and kickflip buffs. Sigil's current crit uses the best qualifying holder on the same team; the charging-zone attack speed reads the actual aura buff. Current-state rows are omitted when no body is available and in hypothetical pickup previews. Existing effects are never granted by viewing a tooltip.

Equipment details are appended through LookingGlass's `GetEquipmentExtras` hook on HUD/scoreboard tooltips. The hovered equipment's own quality index determines the result, including alternate equipment; an unrelated active slot is never used to guess its tier. Native descriptions and LookingGlass's cooldown display remain intact. Pickup/logbook prose remains native; this equipment hook does not add calculated rows there. Dedicated third-party calculators for a quality variant take precedence.

StarstormSquared 1.9.1 is now audited for the item changes relevant to these calculations. Portable Reactor's combined duration and active damage bonus still work when Squared replaces invulnerability with 100 armor. In Gadget's damage-only mode, the summary explicitly marks the on-hit chain/remote bonuses inactive. The mods' native prose can still describe their own defaults; no mechanics are patched to make prose match.

Mappings and numeric accessors are cached; there is no added Update/FixedUpdate scan. Family counts and active state are read when LookingGlass requests a tooltip. MoreQuality supplies its own buff names, which Extensions leaves alone. If the MoreQuality integration cannot initialize, Starstorm calculations fall back to native text rather than showing incomplete totals. MoreQuality remains optional and is not a Thunderstore dependency of this package.

Version 0.3.3 uses its actual highest-tier and half-strength extra-copy rules. New Hallowed/Hex rows describe Quality contributions or overrides while retaining native base prose. They do not simulate every base-game effect or combine every native Hallowed parameter into a final player stat. Conditional and shared effects are labeled; current rows use actual buffs or stored state where available. See [content audit](Source/docs/CONTENT-AUDIT.md) for precise coverage.

## Additional content

Faithful, Classic Items Returns, VanillaVoid, Fortunes From The Scrapyard and Starstorm2Lost receive on-demand totals for their registered item/equipment rules. Faithful's Quality variants read their native live values. Normal and quality copies are counted once, not independently added to an already effective count. Configured variants and balance values are read live. Consumed items do not receive invented passive bonuses.

Current rows include supported earned buffs, Spray Can uses and Moonshine Flask's stored damage. They are omitted without the necessary character/component and in hypothetical pickup previews. Target-dependent effects, stage-credit modes and random-drop weights are labeled as parameters/contributions rather than fictitious final stats. Chance values are nominal unless explicitly stated otherwise; they are not a universal luck/proc simulation.

Dedicated LookingGlass calculators registered by the content mods take precedence. Lost in Transit, Spikestrip, Forgotten Relics and ZetAspects already supply integrations and are left in charge of their own tooltips. Rising Tides aspects remain with the aspect integration. Ethranet's generated Pink effects keep their native rolled descriptions; only Clippy gains an absorbed-effect count. Unsupported versions preserve native text.

## Additional survivors

Optional support for **Honey 0.3.0**, **Elementalist 0.1.3** and **Ziro 1.0.2**. Enable or disable it with **Additional survivor details** in the addon configuration.

Honey gains compact English skill/passive details. Elementalist's sword, axe and crossbow skills retain their English damage/mechanics descriptions with verified proc and timing additions. Ziro's skill names, descriptions and overview are provided in English. Damage percentages refer to base damage. Nominal firing intervals describe the firing state; sustained output also depends on interruptions and cooldowns.

The module reads installed balance fields, charges and recharge metadata. LookingGlass provides standard cooldown/proc rows when its ability option is enabled. Multi-part attacks list separate coefficients. Existing third-party proc registrations take precedence. Some LookingGlass per-item estimates accept a single proc value and cannot model every charged/combo mode. See Source/docs/SURVIVOR-SKILLS.md for audited coverage.

## HUNK

Weapon tooltips in loadout, inventory/scoreboard and pickup views show damage, proc coefficient, magazine, reload time and nominal RPM for the audited weapons. Item descriptions and pickup tokens are mapped directly from each catalog weapon's ItemDef, independently of its firing skill. Weapon stats are not multiplied by the number of weapon items. Damage percentages refer to base damage. Shotgun damage is listed per pellet with pellet count. RPM is derived from firing-state duration, not an observed sustained firing measurement; reloads, charge/aim time, interruptions and fixed updates can change actual firing rate. Attack-speed scaling is marked explicitly.

Round-by-round reloads show empty-magazine time and the insertion interval. Reload times are base values divided by attack speed. Infinite-reserve weapons can still require magazine reloads. Unbounded reserve ammunition has no capacity row.

Attachments have a separate, color-coded list below base stats. It describes available attachment effects, not a claim that every listed attachment is currently equipped. Disable **Weapon attachment notes** for shorter tooltips. Some effects differ from upstream prose; these values follow the audited implementation (for example the Magnum laser uses ×2 headshots).

Includes ATM-4 and rocket launcher details, Mangled's stack threshold/duration/burst, and Perfect Dodge's immediate Utility refund. Cosmetic knife selections retain their original HUNK descriptions in English, without additional stats. Skill cooldown text remains owned by LookingGlass on standard slots when its ability-stat option is enabled; Misc slots receive our own details.

Original skill tokens are retained. The shared language resolver supplies English descriptions across loadout and Skills views, avoiding the old unregistered-token approach. Unclosed native HUNK keyword style tags are balanced.

The weapon wheel shows weapon stats without the attachment section. A narrowly matched display hook scopes this shorter rendering to the wheel's description read. Inventory/scoreboard and loadout tooltips retain attachment notes when enabled.

## HUNK-only item bonuses

When the tooltip's character is HUNK, these items also show a short **HUNK Bonus** section in English:

| Item | Additional HUNK effect |
| --- | --- |
| Backup Magazine | +1 Fake Ammo per copy after a successful reload; infinite-reserve magazine reloads bypass this bonus. |
| Bandolier | Ammo packs refill the current magazine with Fake Ammo up to its capacity; this refill does not increase with item copies. |
| Alien Head | Adds 25% of the base ammo pickup per copy, or 10% with Green Alien Head installed. |
| Brainstalks | Gunfire consumes no ammo while its buff is active. |
| Lysate Cell | +1 Fake Ammo per copy on weapon swap. |
| Purity | Magazine capacity is multiplied by `1 + copies`; ammo consumption is unchanged. |

Fake Ammo is spent before real ammo and lost on reload or weapon swap. Bandolier's amount follows the 1.5.3 implementation, which refills to a full magazine rather than the half-magazine amount found in older prose.

Scoreboard tooltips use their supplied character owner. Command previews that omit an owner use the current local body. No live HUNK body means no HUNK note. Other survivor tooltips remain unchanged. Existing descriptions, LookingGlass calculations and preview headings are preserved. Quality variants use their base family for these notes. These notes follow **HUNK details** and remain available even if LookingGlass item calculations are disabled.

## Quality

Hover any supported family member to see **normal + Uncommon + Rare + Epic + Legendary** counts together. The normal effect uses the full family count; quality extras use the appropriate weighted, multiplicative or highest-tier formula. Quality already includes variants in its effective base count; Extensions subtracts them before reconstructing the family, preventing double counting.

Vanilla items retain their original LookingGlass description, calculation formatting and preview headings, followed by combined Quality calculations. LookingGlass's base calculations use the full effective family count. Quality variants retain the hovered tier's own description, followed by base stats for all copies and combined effects; their description is never replaced by that of the highest tier. Items without quality copies retain their original tooltip unchanged.

When an audited combined row already gives the final result, its obsolete vanilla calculation is omitted from either tooltip. This applies to Syringe, Hoof, Energy Drink, Feather and Pearl's health when an Uncommon copy is present. For example, one Rare Syringe shows **60% total attack speed**, without a separate 15% baseline to accidentally add again. Mixed normal/quality copies still contribute to the total. Native item prose and unrelated effects stay intact; independent extra effects retain their base calculations.

Current Quality bonus rows now read real accumulated or active state for these item families: Hunter's Harpoon, Predatory Instincts, Brainstalks, Berzerker's Pauldron, Warbanner, AttackSpeedPerNearbyAllyOrEnemy, Kinetic Dampener, Ghor's Tome, Irradiant Pearl, Cautious Slug, Bison Steak, Infusion and Personal Shield Generator. For example, 20 Uncommon Harpoon quality buffs show a **current +10% movement speed bonus**, alongside its per-buff gain and maximum. These current rows describe the Quality contribution, not the character's total stat from every item. Buff resets/expiry and stored values are read afresh when the tooltip is requested. Missing live body/tracker data omits the current rows. Pickup previews use the current accumulated buffs with the preview's hypothetical item counts; they do not grant extra buffs.

A row marked **family total** is the resulting value including normal copies, rather than another bonus to add to the baseline. Conditional rows describe the named trigger or maximum; they are not a full player-stat-sheet simulation. Luck, attack proc, enemy state and temporary buffs may still affect outcomes. Team-based shrine pricing uses the highest quality among connected living teammates.

Mocha's quality bonus goes to only one stat at a time: attack speed or movement speed, whichever multiplier relative to its base value is lower. Sprint is excluded; ties favor movement speed. The tooltip shows that conditional rule rather than claiming both bonuses apply simultaneously or guessing the active recipient from already-modified stats.

When LookingGlass requests the next-pickup preview, calculations use an immutable extra copy without changing inventory. A missing player inventory preserves the original tooltip. If another addon already registers a dedicated calculation for a quality variant, its tooltip takes priority.

The highest active tier is identified separately in the summary, since some mechanics follow that tier. Supported numeric formulas are listed in the included source. Effects without a separately audited numeric formula remain explained by the native quality variant descriptions; equipment-quality tooltips are outside this release's item integration. No statistics are guessed for placeholders or inactive content.

## Starstorm2 / StarstormSquared

Calculated rows use actual loaded Starstorm2 configuration fields, current copy counts, and team totals where required. Available beta items can be described if their ItemDefs are active; disabled content is not enabled by this addon. Unknown items preserve their original tooltip.

StarstormSquared's restart-required options are read at initialization: Erratic Gadget's three modes, void-lightning toggle and Portable Reactor's armor replacement. Erratic Gadget respects the fixed ×2 mixed mode or stacking `3 + 1.5 × (copies - 1)` damage-only mode. Unsupported Squared versions are deliberately skipped. This is not a generalized calculation engine for arbitrary third-party rebalances.

All inventory work is requested by tooltip generation, with cached family/type mappings. There is no per-frame inventory scan. A family normally takes five count reads; explicitly team-based effects inspect teammates on demand. Unrelated items skip the HUNK bonus inventory work. CPU usage has not been profiled in game.

HUNK weapon strings are reused while their inputs are identical, including the wheel's repeated reads. Compiled readers check the actual live fields/config values without repeated reflection or numeric boxing. Each weapon stores only its current snapshot and up to four display variants; changed inputs refresh all variants immediately. Attachment and proc display toggles select the matching variant.

Full dynamic item tooltips are not cached: current inventory, health, luck, team counts and loaded balance fields continue to be read on demand. Quality reuses only its pure extra-effect text when the five tier counts, level and bonus-health inputs exactly match the latest request. Changed inputs refresh it immediately, with no timer or stale window. Starstorm caches direct field accessors rather than balance values; team-based formulas read a fresh team total once per tooltip. HUNK bonus notes reuse that request's Quality inventory snapshot where available. See `Source/docs/PERFORMANCE.md` for the measured offline scope and reproduction steps.

## Configuration and validation

Configuration: `BepInEx/config/community.lookingglassextensions.cfg`. All three display options default to enabled. LookingGlass's **Item Stats Calculations** option must be enabled for calculated item additions.

Quality buff icons also get readable English names and short explanations when **LookingGlass → Buff Info → Buff Descriptions** is enabled. For example, `bdKillMoveSpeedUncommon` becomes **Hunter's Harpoon — Momentum (Uncommon)**. Text definitions cover Quality 0.8.5's 29 four-tier buff groups and 19 standalone buffs (135 definitions), and are registered only for available runtime buffs. Other mods' existing registrations take priority. Swapping the game language reapplies the English addon texts; vanilla descriptions are preserved. This feature is independent of item calculations, changes no buff visibility, and uses LookingGlass's existing tooltip handler without adding an update hook. Inventory-dependent effect strengths remain in the calculated item tooltips.

Version 0.2.11 fixes the private-field access error that prevented 0.2.10 from registering those names in game. Replace the previous addon DLL through your mod manager and restart the game; a running instance cannot pick up the replacement automatically. The log now reports newly registered token pairs separately from prepared definitions.

This build has been compiled and checked with source-coefficient, mixed-stack, nonlinear, Squared-mode, binary-schema, dependency, rich-text and no-gameplay-write checks. MoreQuality's numerical vectors are checked against its actual published DLL. Earlier offline previews covered HUNK/Quality; the new MoreQuality rendering has automated text/style checks. **Version 0.4.19 has not been tested in game or multiplayer.**

The package includes this project's source, locked dependencies and reproducible build instructions in `Source/`. No HUNK, LookingGlass, Quality, SS2, Squared or game binaries/assets are redistributed. See `Source/docs/AUDIT.md` and `Source/docs/CONTENT-AUDIT.md` for evidence, reproducible checks and limitations.

Independent community addon; not affiliated with the supported mods' authors.
