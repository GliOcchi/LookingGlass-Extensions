# MoreQuality integration audit — 2026-10-30

Supported: MoreQuality 0.1.0, Quality 0.8.5, Starstorm2 0.6.46, LookingGlass 1.16.3; optional StarstormSquared 1.9.0 or 1.9.1.

MoreQuality public source: [bbec0a481a5c66b1a7a6a5951deb3addd11f8fd1](https://github.com/rewouh/ror2-more-quality/tree/bbec0a481a5c66b1a7a6a5951deb3addd11f8fd1). The installed DLL, not README claims, is the authority for this integration. Source and private ILSpy inspection were compared for stacking semantics. No upstream code, DLL or artwork is packaged here.

Inspected installed DLL SHA-256:

```text
MoreQuality 0.1.0: C623A3B6E44C7F901ABC6DD65F07864CC2C01BB68B8145945E0DC76BA0EC5794
StarstormSquared 1.9.1: BBF407ABA8BF09484C0164CCFF2907F94BF17BC14F23270AA54B6F129014EA47
```

## Discovery and hooks

The existing Quality integration intentionally reflects Quality's own public static group fields. Third-party groups do not appear there. MoreQualityAdapter instead obtains its actual registered groups from `MoreQuality.QualityContent.Group(ItemDef/EquipmentDef)` once during RoR2Application.onLoad, after its soft dependency has initialized. Only non-null registered groups are mapped. There are 30 item families and six equipment families in the inspected release. Runtime logs show the actual number mapped.

Inventory effective base counts already include all four variants. Reuse QualityGroup.Snapshot to subtract the variant counts before reconstructing a family; normal copies contribute to base effects exactly once. Hypothetical previews add one copy of the hovered tier without changing inventory. Calls without an inventory retain existing behavior/native text.

Item descriptions use the existing LookingGlass GetItemDescription detour. MoreQuality is handled before the ordinary Quality and Starstorm paths, preventing two Extensions summaries. The hovered native description is kept. Known baseline rows are replaced with the complete numerical result, with a single combined heading and an intact font-size wrapper. A third-party registered quality calculator takes precedence.

Equipment uses LookingGlass.GetEquipmentExtras(CharacterMaster, EquipmentIndex); it appends details without replacing native descriptions, cooldowns or the original extras. It uses the exact hovered index, never the owner's active slot (which would mislabel alternate equipment). The hook covers the HUD/scoreboard views LookingGlass routes through that method, not every pickup/logbook surface.

No new Update/FixedUpdate handler, gameplay hook, inventory mutation, spawned object or stat write is added. Startup reflection and compiled live numeric accessors are cached. Buff state is read only when a tooltip is requested; team scans are limited to the Sigil/Core summaries that actually use other holders. No frame/FPS/Mono timing claim is made.

## Semantics checked separately from numerical constants

| Family | Interpretation |
| --- | --- |
| Armed Backpack | Sum extra missile damage, retain base damage for every copy; highest-tier blast radius/visual size. Legendary missile speed cap is ×0.6. |
| Blood Tester | Highest-tier Rush strengths; duration = highest duration + quality copies − 1. Current state reads BloodRush. |
| Coffee Bag | The additional roll is independent, `(highest chance − base chance)/(1 − base chance)` × attack proc, not a guaranteed replacement roll. Both rolls can succeed. Espresso refunds sum by quality once the existing bean count is at least configured maxStax (normally 5), not the larger family-scaled buff cap; current bean buffs use actual SS2 stat fields. |
| Trematode | Sum spread targets; highest spread radius. |
| Diary | Normal Diaries are consumed first; quality Diary consumption grants one random item of its own quality. No fabricated stacking count. |
| Fork | Complete damage = ordinary configured percent × family count + summed quality bonuses. No obsolete ordinary-only damage row. |
| Guarding Amulet | Barrier is a sum of quality fractions of the original rear hit when the base reduction applied; Legendary stun is 1s. |
| Malice | Summed extra-hop chance capped at 90%; highest extra-hop count. Every hop rolls separately. |
| Molten Coin | Trigger chance is max(configured, highest quality); burning-kill gold sums, before native difficulty scaling. |
| Needles | Highest chance/count; original configured per-needle damage × full family count, original proc coefficient; Legendary bleed. |
| Universal Charger | Existing stacked cooldown divided by `1 + sum(timer reduction)/100`. Legendary refreshes other eligible non-primary skills. |
| Uranium Horseshoe | Sum quality speed/jump bonuses on top of base effects. The numeric owner is misspelled UraniumHoreshoe in SS2. Legendary stomp lerps 150–600% base damage over landing speeds 20–60, radius 10m, proc 1. |
| X-4 | Highest initial chance + per-copy values minus the best copy's extra. Legendary grants two effects; timed effects last 5s. Barrier is a separate instantaneous effect. The actual damage Stim is 25%, not guessed from prose. |
| Cryptic Source | Sum refund per eligible enemy, at most three enemies. Legendary doubles both radius parameters. |
| Field Accelerator | Max(configured charge, highest quality), not additive. Charging-zone attack speed contributions sum; current aura strength reads its real buff stacks. |
| Hunter's Sigil | Highest radius. Crit is the maximum summed contribution of one holder on the same team, not a sum of every player's crit. |
| Jet Boots | Highest float recharge, even though a temporary underlying integer field is rounded up. Blast base damage is max(configured, highest quality) plus normal per-copy scaling. |
| Man o' War | Highest initial + own-tier extra chance, capped at 90%; highest jellyfish blast damage/radius, proc 1. |
| Speakers | Highest launch height. Actual landing damage depends on impact speed; Legendary doubles it, bosses cap at 10% max HP, proc 0. No pretend current target-specific damage. |
| Strange Can | Radius = 2m + victim Intoxicate stacks × highest radius gain. Spread stack count uses first-plus-extra. The visual explosion does not deal a separate blast hit. |
| Metronome | Summed damage only while the actual charged buff exists; current inactive contribution is zero. |
| Droid Head | Highest added life/extension. Summed chance capped at 100% triggers another base summon attempt, not an unconditional second drone. |
| Erratic Gadget | Highest chain chance; first-plus-extra remote chance. Squared's damage-only mode skips the original on-hit trigger, so these unreachable bonuses are marked inactive. |
| Galvanic Core | Highest stun parameter enters SS2's hyperbolic roll. Damage against razed targets sums. Random debuff number/duration uses the highest-quality holder among player bodies, not the hovered holder alone. |
| Green Chocolate | Min trigger threshold; max configured/highest damage and crit. Read the actual active Chocolate buff for current bonuses. |
| Insecticide | First-plus-extra instant-kill roll per matching poison tick; bosses excluded. Chance text is capped at 100%, matching roll saturation. |
| N'kota's Heritage | Highest quality converts player world-drop rewards; AI direct rewards are not converted. |
| Portable Reactor | Full stacked base duration + highest quality duration; AI divides only the base initial duration by four. Damage sums while BuffReactor exists, including with Squared's 100-armor replacement. Legendary affordable chests gain one drop, not an unconditional exactly-two guarantee. |
| Swift Skateboard | Highest minimum maxStacks parameter plus configured ordinary per-copy max stacks; summed attack speed per actual kickflip buff. Current movement/attack bonuses use live buff count. |
| Shackled Lamp | Highest skill-use interval; first-plus-extra follow-up chance capped at 90%; 40m target search. |

Equipment follows the actual single hovered tier: thrust duration/ram, headband first-hit multiplier, banner radius/cap, Magnet's once-per-pickup world upgrade roll, MIDAS's current-health cost/player payout multiplier, and White Flag's radius/healing/duration/filter. MIDAS rounding and reduced-health payout basis are stated; no fixed gold value is invented. No unrelated active equipment is used to infer tier.

## Squared 1.9.1

Privately inspected installed ErraticGadgetItem, PortableReactor and ConfigOptions. Covered item behaviors remain: Gadget mode 1 gives ×2 lightning; mode 2 gives ×(3 + 1.5 per extra copy) and skips on-hit Gadget lightning. Supported lightning proc scaling and Royal Capacitor's damage-only special case remain as previously audited. Reactor gives 100 armor and removes its damage-rejection instruction. Read the same restart-required config keys once at startup. Retain all version guards for unknown releases; if MoreQuality cannot initialize, skip Starstorm calculations rather than present incomplete totals.

## Verification and limits

Version 0.3.0 compiles with zero warnings/errors. The verification project emits three pre-existing NU1900 warnings because vulnerability feeds are unreachable; dependencies were already restored. Results: 1,983 pure/source/binary regression checks; 511 MoreQuality/Squared binary/schema checks; 29 actual-game field-access checks. The MoreQuality audit checks every four-tier coefficient vector against actual `.cctor` IL and proves the registered item/equipment sets match coverage. Tests include mixed counts, configured bounds, inactive buffs, previews, rich-text balance and Squared modes. Earlier HUNK/Quality checks remain intact.

These are static/offline checks, not an in-game hook, visual, multiplayer or performance test. MoreQuality's native prose can still contain default numbers, as documented by its author; computed rows read audited live SS2 settings. Other mods that change mechanics beyond the audited set can invalidate assumptions. The user's installed DLL/configuration was not replaced during development; this release is supplied as a new package for testing.
