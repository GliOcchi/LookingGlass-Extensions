# Survivor skill integration — 0.4.19

Evidence date 2026-11-18. Installed assemblies were inspected with ILSpy and Mono.Cecil. Public pages for the exact installed versions could not be fetched during this review.

| Optional plugin | Version | Coverage |
| --- | --- | --- |
| Honey (com.YourName.honey) | 0.3.0 | Seven combat skills and two selectable passives |
| Elementalist (com.Nebulos.Elementalist) | 0.1.3 | 27 skills across fire sword, axe and crossbow, Bomb and the fire passive |
| Ziro (com.tox.zero) | 1.0.2 | Eleven combat skills and Boldness, with English names/descriptions and overview |

Original skill tokens are retained. Only available catalog SkillDefs matching the audited prefixes are mapped. Unknown versions retain native descriptions. Content mods remain optional.

## Sources and decisions

- Honey damage/timing come from ThrowBanana, BananaBunch, ThrowBananaPeel, GroundPound, GorillaLeap, FourLegRush and ChestBeat. The banana explosion and blast helper use proc 1. BananaPeelTrap arms after 0.5s, triggers within 3m, blasts within 5m, and expires after 15s. Banana Energy refunds occur on use.
- Thick Fur checks the combined-health fraction against 0.5. Chest Beat heals through HealthComponent.HealFraction.
- Elementalist's native English prose lists damage and effects. Added per-hit proc values, charge/shot timing, the combo finisher coefficient and primary/explosion distinction. Its named loadoutTitleTokens allow LookingGlass to add cooldown rows to the extra weapon rows. Passive burn is 50% attacker damage per second per stack, decays by one stack every 2s and has proc 0.
- Ziro's HunterBalance values reflect restart-required configuration. PrimaryBolt fires one 70% bolt per nominal 0.2s, with attack-speed scaling. Piercing Volley fires two bolts at proc 0.7. Arrowstorm uses proc 0.4. Salvo lists fan/charged modes separately. Recall uses proc 0.5 per return and heals based on actual damage. Flame Grave's burst uses configured base plus per-shadow damage.
- ZeroApex supplies Wild Hunt's 8s duration, bonuses and 0.5s critical-hit refund. Critical-damage addition is labeled in percentage points.
- Only absent uniform proc entries are registered with LookingGlass. Salvo, Fiery Flourish and Bomb receive no speculative single proc registration. Verified charged/combo/follow-up coefficients appear separately.
- Native English descriptions may contain startup-captured values. New numeric additions read live fields through cached accessors. No Update/FixedUpdate loop is added.
- LookingGlass handles standard cooldown/proc supplements. The shared resolver also covers the Skills view. Exact line placement depends on the active UI mods.

## Validation

Release compilation passed. The full regression/source/schema suite passed 3,355 checks, including the compiled no-gameplay-write audit. The installed-content pass added 1,502 checks, including survivor field paths and text, and the real game assembly access pass added 58 checks. NU1900 warnings indicate unreachable package-audit feeds.

In-game presentation, multiplayer and performance validation are pending. The remaining manual check is to hover standard and alternate loadout skills for all three heroes, including Elementalist weapon rows, and compare one skill in the in-game UI.

## Installed evidence hashes

- HoneyMod.dll F69C20D07BA61F674549079F1C063219CE2EB2D8D5A49BC7342585B7D9E60DD5
- ElementalistMod.dll 0BFC8AEB01693F397C37471D7D0EB27069568D4AF4B8B25B6FAF5BDF315E3640
- Zero.dll 158496EDA353B7A14F9DB564F105BCF108C5837E9872C95EAC7BCD5561A2004E
