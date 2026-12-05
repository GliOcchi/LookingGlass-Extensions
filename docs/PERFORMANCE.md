# Performance pass — 0.2.7

The main repeated work was the HUNK weapon wheel's description read in Update. It rebuilt a weapon string each time, repeatedly looking up fields through reflection, boxing values, formatting numbers, constructing WeaponView and concatenating strings. Full weapon tooltips followed the same path.

Weapon data now has a reader compiled once per distinct mapped weapon during initialization. It reads live values into a value-type snapshot. A cache compares all snapshot fields on every request and returns the existing string for an unchanged state/display variant. There is no per-frame formatting on a cache hit, no per-read reflection, no numeric boxing in that capture, and no timer-based staleness. Live field/config changes invalidate the text immediately.

The cache retains only one current input snapshot and at most four output strings per mapped weapon: attachments on/off and proc row on/off. It is shared between that weapon's item and firing-skill descriptions. Input changes discard all four outputs, and module disposal releases the entries. There is no history of arbitrary inventory combinations, masters or runs.

Other reductions:

- Weapon descriptions skip the unused original-language resolver and duplicate dictionary lookup.
- LookingGlass config entry references and the shared proc registry are retained; entry values and registry mutations remain visible.
- Unrelated items exit before HUNK body selection or five-tier inventory reads.
- Vanilla Quality tooltips reuse the existing LookingGlass result when its count already matches the requested family count, and do not extract unused base-stat text.
- Full item tooltips remain uncached to preserve health/luck/config/team/buff/inventory-dependent calculations. The 0.2.8 pure Quality-extra cache is described below. No new Update loop, timer, coroutine or inventory scan was added.

## Reproducible offline measurement

After running Verify.ps1, execute from Source:

```powershell
dotnet tests/bin/Release/net8.0/Verification.dll --benchmark
```

The benchmark warms both paths and takes the median of five rounds of 100,000 stable MUP wheel-description reads per path. Both read inputs using the same compiled reader. The comparison isolates rebuilding the production text formatter versus retrieving its snapshot cache. It excludes Unity, the language hook, config lookups, actual rendering, other mods and the game loop. Allocation counters cover the loop on the executing thread after warmup.

The recorded run on .NET 8.0.33 measured approximately 1,262 ns/read and 5,192 bytes/read rebuilding text, versus 17.9 ns/read and zero bytes/read using the cache (about 70× faster for this narrow stable-text path). See PERFORMANCE.json for the recorded raw values. These are synthetic desktop .NET measurements, not a benchmark of the previous full plugin, not Unity/Mono measurements, and not evidence of a particular FPS or whole-game CPU improvement. Startup compilation and cache misses still do work.

Correctness checks include 10,000 repeated reads reusing the same string, all nine snapshot inputs invalidating the cache, live compiled reads observing mutated fields/properties, separate wheel/full/proc variants, and formatting equivalence across all 24 standard weapon profiles and four display variants. Existing item/Quality/Squared correctness and binary-schema checks also remain in the verification run. Runtime Unity/Mono validation of this optimized build has not been performed.

## Dynamic calculation pass — 0.2.8

QualityRules.Render is a pure function of family ID, five tier counts, level and bonus health. Each family now keeps only its latest input tuple and extra-effect string. Inputs are still captured on every request; any change rerenders immediately. This cache excludes native descriptions, LookingGlass results, body/master references, font/layout state and the complete tooltip. It cannot freeze native luck-, health-, buff- or inventory-dependent calculations. Team-based quality effects use the freshly computed team tuple as input. Requests with the same tuple can safely share this pure text across characters; characters with different inputs refresh it.

For HUNK's six special items, the wrapper shares the request-local Quality snapshot with its bonus notes only when both group and inventory owner match. The tuple already contains any preview copy, so it is not added twice. If no matching snapshot exists, counts are read afresh. This context is local to the call rather than a global or cross-frame inventory cache.

Starstorm now keeps compiled numeric field getters per item/field. A getter is compiled once on first use; subsequent accesses read the actual static value directly as double, without boxing or constructing `item.field` strings. Updating a balance field is visible on its next read. Lookup metadata is bounded by registered item fields. There is a one-time getter-compilation cost on first use. Team-dependent cases calculate their team count once within each render; the next tooltip scans again, so changes are not hidden by a persistent team cache.

Run after Verify.ps1:

```powershell
dotnet tests/bin/Release/net8.0/Verification.dll --dynamic-benchmark
```

The recorded .NET 8.0.33 run used five rounds of 100,000 calls after warmup:

| Isolated operation | Median per call | Allocated per call |
| --- | --- | --- |
| Rebuild unchanged mixed-quality Lens-Maker extra text | 421.911 ns | 640 bytes |
| Reuse that pure extra text after input comparison | 29.815 ns | 0 bytes |
| Read a numeric field through reflection/conversion | 53.332 ns | 24 bytes |
| Read the same live field through its compiled getter | 21.026 ns | 0 bytes |

See PERFORMANCE-DYNAMIC.json for raw results. The measurements exclude inventory capture, upstream LookingGlass, full tooltip composition, Unity and the hook; they are not whole-mod/game performance or FPS measurements. They do not imply that every item or changing-input case gets the same speedup. Cache misses still perform the original formulas. Tests compare cached versus uncached results after changes to each tier, level, bonus health and pickup preview; check changed float/int/double fields; and verify one fresh team scan per request.

## Current state rows — 0.2.9

The 13 current-state integrations read only their relevant four quality buff counts, one stored buff count, or one synchronized master field on tooltip requests. Buff indices and tracker field readers are resolved at initialization. Derived current text is cached against every live input (item tiers, buff tiers, stored value and active flag), bounded to the latest tuple per integration. It does not cache body/master objects or historical progression. Resets are reflected by the next read; no polling, kill counters or recalculation hooks were added. These new reads and selective baseline-label filtering are outside the older microbenchmark measurements.
