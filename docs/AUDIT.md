# Audit record — 2026-10-27

Latest addition (0.4.0, 2026-11-02): see [CONTENT-AUDIT.md](CONTENT-AUDIT.md) for the installed-content audit, MoreQuality 0.3.3, exact versions, focused validation and limitations.

Previous addition (0.3.0, 2026-10-30): see [MOREQUALITY.md](MOREQUALITY.md) for optional MoreQuality 0.1.0 support, the installed StarstormSquared 1.9.1 item audit, hashes, binary verification and limitations. The historical records below describe the earlier releases.

## Pinned evidence

| Component | Audited version / source |
| --- | --- |
| HUNK | rob-HUNK-1.5.3 published DLL; historical ArcPh1r3/Hunk repository unavailable |
| LookingGlass | 1.16.3; [b0d3ff2](https://github.com/Wet-Boys/LookingGlass/tree/b0d3ff2f7ab900907b57cf44a0d805b38247d1d2) |
| Quality | 0.8.5; [16873b1](https://github.com/Goorakh/RoR2_ItemQualities/tree/16873b130d782186bf2425b13090c5885d215a41) |
| Starstorm2 | 0.6.46; [896fbd7](https://github.com/TeamMoonstorm/Starstorm2/tree/896fbd7ff1ec7ce30dc0799e3fe227c586ea6900) |
| StarstormSquared | 1.9.0; [282f2bb](https://github.com/LordVGames/StarstormSquared/tree/282f2bb8b27e280e32b4e6ff9894cb386bc885aa) |

The published versions were cross-checked against Thunderstore and the installed plugin metadata. Private HUNK inspection used ILSpyCmd 9.1.0.7988. Decompiled code and upstream binaries are excluded from the package.

SHA-256 of inspected DLLs:

```text
HunkMod.dll        09BB1932D6BFD0BAF2D57094DE485D2D1C63C8536D2E8E9F971A8FB120FBE8EA
LookingGlass.dll   C6E03938F5F5C76E05326477DA5413D77794CF12597F8DF8901F7580108DEB7A
ItemQualities.dll  97D8656D2AC9D2BD6A72F53AAF1E4F5AFA3A9D16A5F409E6C459107D21B0373E
Starstorm2.dll     601CBCC8BA34E99486BFA9F80B83200B2A24C57742847B8028CA0D0CD7A7E042
StarstormSquared.dll A56D154272CF9F67EA3AA4A904CDBD657A6CE0C9BCE640806EA6E510A4F90BFC
```

## Hook choices

LookingGlass `ItemStats.cs` installs an ILHook on LoadoutPanelController.Row.FromSkillSlot. Its `AddProcCDToLoadoutPanel` excludes LOADOUT_SKILL_MISC and LOADOUT_DRONE. `ProcCoefficientData.cs` contains no HUNK entries. Its unknown-skill fallback of 1 was not used as evidence for HUNK values.

Extensions hooks `Language.GetLocalizedStringByToken` and resolves only recognized HUNK descriptions/keywords in English with a reentrancy guard. It does not change SkillDef tokens, activation states or slot categories. Original keyword tags are balanced. This covers the common resolver used by loadout and formatted Skills text while preserving token registration.

Version 0.2.2 also maps each audited catalog weapon's ItemDef.descriptionToken and ItemDef.pickupToken to that same renderer. HUNK BaseWeapon.CreateWeaponDef assigns its weapon description token to both item fields; firing SkillDefs use separate BODY_SHOOT tokens. Registering only SkillDefs missed inventory and scoreboard descriptions. Item contexts request proc directly, independently of LookingGlass's skill-proc option. No new hover hook or ItemDef write is introduced. Cosmetic knife selections keep their original English text.

WeaponRadial.Update reads primarySkillDef.skillDescriptionToken directly into a small center text field. Its one matching Language.GetString call is replaced with an English lookup scoped by a thread-local radial context and restored in finally. As of 0.2.3, this context suppresses only attachment notes, retaining weapon stats in the wheel. The rest of the method, name/ammo/bar fields and all gameplay behavior remain untouched. A failed IL match disables the HUNK module rather than leaving a partially installed integration. This display-only hook is disposed with the language hook.

For items, Extensions wraps LookingGlass's five-argument `ItemStats.GetItemDescription` rather than adding a competing hover handler. Existing text formatting/font size is retained. Supported Starstorm summaries replace the computed portion. Quality reuses original vanilla calculations at the family count and adds audited quality mechanics. Dedicated third-party quality-variant registrations take precedence. Unsupported items, errors and unavailable inventories preserve the original result.

## HUNK implementation findings

- Base values come from loaded weapon definitions and audited firing-state fields. The 24 profile keys, fixed overrides, pellet counts and state paths are in HunkProfiles.cs. Fixed duration overrides include charge plus fire time where needed (Sparkshot 1.8s, Railgun 4.5s), and the unmodified MGL's doubled 2s cycle.
- Nominal RPM = 60 / state duration. This is not a DPS or sustained-fire measurement. For example MUP can interrupt before its full state duration, so this is not a hard maximum.
- Standard reload state ends at reloadDuration / attackSpeed; ammo commit occurs earlier (84%). RoundReload's empty-magazine path is `(2 × reloadDuration + 0.4 × magazine) / attackSpeed`, including startup, insertion checks and exit.
- HunkController.AddAmmoFromIndex adds ammunition without clamping. AmmoTracker's 9999 display/counting threshold is not a reserve storage cap; no false capacity is shown.
- Mangled stacks last 15 seconds; reaching six consumes them and triggers 22 × attacker.damage with proc coefficient 0. Knife damage is 200%, proc 1. Survival Kit applies two stacks per hit. Knife skins do not change these values; Stun Rod only changes presentation.
- Perfect Dodge restores Utility stock to maxStock. Standard Step's successful dodge grants 0.75s invulnerability. Urostep has its own state timing and is not labelled with Step's invulnerability value.
- ATM.Shoot uses 80 damage coefficient, or 1 with disableInfiniteRocketLauncher; its damaging blast has proc 1. It does not consume ammunition. RocketLauncher uses 120 damage coefficient and blast proc 1.
- Attachment notes follow the corresponding weapon Shoot/Reload/RoundReload/Charge states, weapon catalog attachments and HunkController ammo pickup branches. MUP has 600% brake damage, 33-round magazine and half reload time. Magnum laser is ×2 in code; GrenadeLauncher Shoulder Stock's 4400% coefficient applies in its ICBM branch only. MGL cylinder removes its base-duration doubling. These implementation details take precedence over inconsistent prose.

## Item formula review

### Final totals and current state — 0.2.9

QualityRules has five audited family-total replacements: Syringe, Hoof, SprintBonus, Feather and Pearl's health if UncommonCount > 0. QualityBaselinePolicy removes only their corresponding LookingGlass calculation labels (including native colored label wrappers), retaining closing size tags, preview headers and every other row. Vanilla filtering starts after its exact native description, preserving the prose. The Pearl health baseline remains if no combined health row is produced. Additive/multiplicative extra mechanics on other items keep their independent baseline rows. Regression cases include the single Rare Syringe (60%, no separate 15%) and one normal plus one Rare (75%).

QualityCurrentAdapter resolves the published BuffQualityGroup's four variant indices at initialization. On each relevant tooltip request it reads those counts from the supplied owner's body, excluding vanilla buff counts. The exact count sum is used even if changed quality tiers leave counts above the nominal current-tier cap. Single buff indices and the synchronized CharacterMasterExtraStatsTracker.SteakBonus / QualityInfusionBonus fields are read directly. Missing current-state data does not produce a fabricated zero. Runtime reads do not add components, mutate buffs, change inventory or force stat recalculation.

Source findings for current rows:

- MoveSpeedOnKill: weighted item coefficient (.005/.006/.007/.01) times total quality KillMoveSpeed buffs. The current bonus is not inferred from number of kills or item copies alone.
- AttackSpeedOnCrit: (.01/.02/.03/.05) times the total quality AttackSpeedOnCrit buffs.
- KillEliteFrenzy: (.1/.2/.4/.6) times total quality KillEliteFrenzyBuff buffs.
- WarCryOnMultiKill: (.01/.02/.03/.05) times total quality MultikillWarCryBuff buffs, applied only while native WarCryBuff or TeamWarCry is active.
- WardOnLevel: .02/.03/.04/.05 times the respective Warbanner buff counts, rather than the inventory tier weights.
- AttackSpeedPerNearbyAllyOrEnemy: the same highest-tier/per-extra-copy attack and diameter coefficients used by the static rules, multiplied by the actual quality kill buffs. The text labels diameter, not radius.
- ShieldBooster: total quality ShieldBoosterBuff / 100 is the current charge fraction. Current additional radius and damage use that fraction times the same maximum coefficients already audited. This reports the current charge, not only the maximum bonus.
- BonusGoldPackOnKill: GoldenGun buff count adds .01 * body.baseDamage per buff. The displayed percentage is of character base damage, not final player damage.
- ShinyPearl: ShinyPearlLuck count * .01 is the active added luck.
- HealWhileSafe: SlugHealth count is current temporary health; TemporaryHealth.cs consumes it on damage, so the old permanent-health label was corrected.
- PersonalShield: PersonalShield buff count is added to base shield.
- FlatHealth / Infusion: current earned flat health comes from the synchronized master fields above.

Only derived text is cached, using all five item counts, all four quality buff counts, stored value and the active flag. Reads always precede key comparison; a stack gain, expiry, stage/death reset, stored-health update or active-buff change refreshes the row on its next request. There is no polling loop. This does not promise in-place updates to an already-open tooltip unless LookingGlass requests it again.

Description identity correction (0.2.6): previously the highest quality ItemDef supplied every family member's description. Now the vanilla branch preserves the original LookingGlass result, calculated at effective family count with its original next/force preview flags, and appends only the family/quality summary inside the existing size wrapper. The variant branch resolves the hovered ItemDef.descriptionToken and separately appends family base stats and quality totals. Highest tier remains calculation metadata, never a replacement description. No-quality families return the original result unchanged. Formatting regression checks cover separate vanilla/variant descriptions, unchanged LookingGlass prefixes, non-duplicated base calculations, preview headers and balanced font/style tags.

### HUNK-specific vanilla item notes (0.2.4)

Only the active RobHunkBody associated with a tooltip gets these additions. A supplied CharacterMaster is authoritative; the local body is used only if no master was supplied, as in LookingGlass Command previews. The note decorates the final item description once and stays inside its size wrapper, preserving upstream descriptions and calculations. No language-global vanilla-item replacement is used.

HunkController.FinishReload/FinishRoundReload add the SecondarySkillMagazine count to displayed ammo; infinite-reserve FinishReload returns before this addition. SwapToWeapon, CycleWeapon and SwapToLastWeapon add EquipmentMagazineVoid count after equipping. ConsumeAmmo spends the excess displayed ammo before reducing the real currentAmmo and bypasses consumption with NoCooldowns. EquipWeapon resets displayed ammo to real currentAmmo, explaining loss of fake rounds on swap. ApplyBandolier adds ceil(maxAmmo * 1f), then caps displayed ammo at maxAmmo: the outdated half-magazine caption is not used. The survivor's SkillLocator_ApplyAmmoPack hook invokes this refill.

AddAmmoFromIndex adds 0.25 per AlienHead copy to the pickup multiplier, or 0.1 when MainPlugin.greenAlienHeadInstalled detects `com.Borbo.GreenAlienHead`. This is additive, not an inferred cooldown-reduction formula. getMagSize and EquipWeapon multiply capacity by `1 + LunarBadLuck count`; additional Purity copies do not repeatedly double it. The inspected installed game's legacy Inventory.GetItemCount forwards to GetItemCountEffective, matching the combined Quality family count used for bonus notes.

Pure checks cover stacking, Green Alien Head, Bandolier's non-stacking refill, preserved sizing and duplicate avoidance. Binary checks confirm the pickup coefficients, full refill and NoCooldowns path. Runtime character gating and UI layout still require in-game verification.

Quality's effective base count already includes each variant. Reconstruct normal count as effective(base) minus four quality counts, then add all five once. Additive coefficients are compared with the pinned source by Roslyn syntax inspection. Highest-tier and multiplicative formulas have separate scenario checks. Source vectors are stored in QualityRules.cs, including conditional labels rather than presenting trigger values as permanent player stats.

Mocha correction (0.2.5): Items/AttackSpeedAndMoveSpeed.cs runs a first stat pass without its quality bonus, divides movement speed by sprintingSpeedMultiplier while sprinting, then compares nonSprintSpeed/baseMoveSpeed with attackSpeed/baseAttackSpeed. Attack speed receives the combined quality bonus only when its ratio is strictly lower; otherwise movement speed receives it. The second pass adds the 0.1/0.2/0.4/0.6 weighted sum exclusively to that selected stat. Earlier Extensions versions matched the weights but incorrectly rendered both switch branches as simultaneous bonuses. The corrected tooltip uses a single conditional row, explains normalization/sprint/ties, and does not try to infer the first-pass choice from final body stats. Regression checks cover the user's normal-plus-Epic example and mixed tiers.

StarstormRules.cs lists explicit coverage; inactive/debug item classes do not imply enabled content. Scalar fields are read from the loaded assembly to honor configuration. Current implementation quirks are preserved: Needles has a fixed needle count and stacking per-needle damage; Erratic Gadget's base proc chance is fixed; Molten Coin damage does not stack; ItemOnBossKill uses the source's suspicious `1 - pow(.97,n) * 100` expression, clamped to a valid displayed roll; LowQualitySpeakers follows its actual radius expression. MSU's inverse-hyperbolic formula was independently inspected.

Squared changes inspected: Erratic Gadget mode 1 fixed ×2, mode 2 `3 + 1.5*(n-1)` and no on-hit proc; eligible lightning proc coefficients are multiplied too, except Royal Capacitor's damage-only path. Void support follows its toggle. Portable Reactor replaces invulnerability with 100 armor when enabled, retaining duration and movement bonus. Restart-required toggles are captured at initialization.

## Coverage and practical limits

### Quality buff labels — 0.2.10

LookingGlass.BuffDescriptions.BuffDescriptionsClass.BuffIconUpdateIcon checks the current language's dictionary for `LG_TOKEN_NAME_` plus runtime BuffDef.name. Without it, LookingGlass displays the internal name and an empty body. An English fallback alone would not satisfy that direct current-language dictionary check.

QualityBuffModule follows LookingGlass.LookingGlassLanguage.LookingGlassLanguageAPI.SetupToken's `LG_TOKEN_` naming convention. As of 0.2.11 it writes through the real game's public Language.SetStringByToken method; the dictionary used for collision/ownership checks is retrieved by cached reflection only during registration/cleanup. Buff names come from actual variant BuffDefs; no BuffDef.name, index, hidden flag, effect or count is changed. Vanilla base indices are excluded. All 29 public four-tier groups and 19 standalone BuffDefs in the inspected Quality DLL have explicit definitions; only available runtime buffs are registered. No raw-name splitting invents effect descriptions. Variable strengths use qualitative descriptions; constants are limited to inspected code (75 armor for ArmorPlateBuff, .01 luck per ShinyPearlLuck, 1 shield per PersonalShield, 1% movement speed per LifeStealSpeed and 1% of character base damage per GoldenGun). Harpoon points to its live item total rather than claiming a fixed .5% per buff regardless of inventory.

Definitions are added to the current language and, if loaded, English. Language.onCurrentLanguageChanged fires after current-language strings load; the handler reapplies missing definitions, including after clearing/reloading strings. An existing name OR description skips the pair to preserve dedicated third-party support. Ownership tracks language/key/value; disposal removes only keys whose current value still matches this module's installed value. The lifecycle adds a language-change subscription, not a buff-icon hook or per-frame loop. LookingGlass's Buff Descriptions option and font-size behavior remain authoritative.

Tests verify exact keys, duplicate avoidance, reload after cleared strings, preservation of complete/partial registrations and ownership-aware cleanup. Published-assembly checks validate coverage of all 135 definitions and SetupToken's signature/prefix. Runtime language switching and tooltip layout still need in-game verification.

### Reported runtime failure — 0.2.11 correction

The user's Solo log confirmed Loading [LookingGlass Extensions 0.2.10] and FieldAccessException for RoR2.Language.stringsByToken inside QualityBuffModule.Register. Its installed DLL hash matched the built DLL, ruling out an outdated installation as the cause. The earlier log's 135 prepared definitions did not mean registration succeeded.

Inspection of the actual installed RoR2.dll confirms the table is private while SetStringByToken, TokenIsRegistered and GetLocalizedStringByToken are public. The NuGet GameLibs reference publicizes the table, allowing the invalid access to compile. The corrected module has no direct IL reference to that private field: cached reflection obtains the dictionary for metadata bookkeeping, and the verified public setter performs token writes. It adds no per-frame work. The log separately reports newly registered token pairs.

The new real-assembly audit passed 29 access checks on the corrected DLL. As a negative control, the actual installed 0.2.10 DLL fails and identifies Language.stringsByToken. The ordinary 1055 checks remain intact. The corrected DLL has not yet been run in game; this resolves the exact access violation demonstrated in the user's log but does not claim a new in-game pass.

This release calculates audited numeric item effects; qualitative, progression-only, equipment and unknown mechanics retain native descriptions. It is not a complete combat simulator: proc/luck/target-dependent effects and temporary buffs are labelled as such. Other rebalancing mods can change mechanics after initialization and are not automatically understood.

Full offline verification passed 1055 checks for 0.2.10. Coverage includes Quality buff definitions and registration lifecycle, replaced-baseline filtering, live accumulators, preview/mixed-stack formulas, rich text, published schemas, optional dependencies and no external gameplay-field writes. The weapon cache suite checks 10,000 stable reads (counted once), all nine snapshot inputs and four display variants across 24 profiles. Dynamic checks cover tier/level/health/preview changes, live field mutations and fresh team totals. See PERFORMANCE.md and its JSON files for the narrow offline benchmarks and their limits.

No Risk of Rain 2 process was launched for this combined version. Visual preview uses an offline approximation of tooltip width and colors; it is not an in-game screenshot or a guarantee against every UI-mod layout conflict. Network vulnerability metadata could not be fetched during offline test restoration; that limitation is separate from passing code checks. Gameplay and runtime hook validation remain for in-game testing.
