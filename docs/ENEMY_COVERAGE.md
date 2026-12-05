# Enemy card coverage

The card uses an explicit summary when available and otherwise reads the installed skill description tokens. It logs a body ID when neither source supplies a description.

## Evidence checked

- Installed RoR2.dll attack states and English body names for the base game and DLCs.
- Installed Starstorm2 language tokens and local attack-state source for the Wayfarer, Clay Monger and Archer Bug.
- Installed Spikestrip DLL and package documentation for Sigma Construct.
- Solo log and installed English elite language files for unidentified modifiers.

## Open evidence gaps

- Aggressive has no confirmed registration or example in the inspected Solo log. Dazing, Condemned and Annihilator have language entries without confirmed active behavior in the inspected profile.
- Remaining bodies without curated text include Poltergeist, Corroded Wurms and some mod content such as Rushrum. Encounter objects, friendly units and unused names also appear in localization. Runtime spawning and coverage of every modded prefab have not been confirmed.

## Solo mod review (0.4.18)

| Source | Coverage reviewed |
| --- | --- |
| [Starstorm2](https://thunderstore.io/c/riskofrain2/p/TeamMoonstorm/Starstorm2/) | Existing super elite summaries and monster tokens. Added Rushrum from its installed spore state. |
| [StarstormSquared](https://thunderstore.io/c/riskofrain2/p/Lordryn/StarstormSquared/) | Optional rebalance. Existing text stays qualitative where configurable. |
| [Spikestrip](https://thunderstore.io/c/riskofrain2/p/Phreel/Spikestrip2_0/) | Sigma Construct and four elite families. |
| [Nemesis Spikestrip](https://thunderstore.io/c/riskofrain2/p/TechDebtCollector/Nemesis_Spikestrip/) | Installed Plated, Veiled and Warped settings select the applicable text. |
| [Starstorm2Lost](https://thunderstore.io/c/riskofrain2/p/Phreel/Starstorm2Lost/) | Agarthan, Equipment Mimic, Kinetic and Eclipsing. The installed hooks confirm combat pulses and the optional regeneration block. |
| [Lost in Transit Legacy](https://thunderstore.io/c/riskofrain2/p/Phreel/LostInTransitLegacy/) | Mech Spiderling, Leeching, Frenzying and Volatile already have summaries. |
| [Realer Rising Tides](https://thunderstore.io/c/riskofrain2/p/prodzpod/RealerRisingTides/) | Mother Mushrum and seven elites already have summaries. |
| [Nemesis Rising Tides](https://thunderstore.io/c/riskofrain2/p/prodzpod/Nemesis_Rising_Tides/) | Existing rework branches use configuration for Magnetic, Nocturnal, Aquamarine and Bismuth. Oppressive and Buffered have their own entries. |
| [EnemiesPlusPlus](https://thunderstore.io/c/riskofrain2/p/TechDebtCollector/EnemiesPlusPlus/) | Version-specific attack text. Added Lemurian and worm variants and clarified Lunar Wisp. |
| [Forgotten Relics](https://thunderstore.io/c/riskofrain2/p/TechDebtCollector/Forgotten_Relics/) | Added Frost Wisp, Coil Golem, Brass Monolith and Sanctum Wisp. The installed ward hook multiplies incoming hit proc coefficients by 0.25. |
| [Fortunes](https://thunderstore.io/c/riskofrain2/p/FortunesTeam/FortunesFromTheScrapyard/) | Updated Synthetic equipment behavior. Gump has an implementation class but an active registered spawn and exact body token were not established. |
| [ZetAspects](https://thunderstore.io/c/riskofrain2/p/William758/ZetAspects/) | Aspect and elite balance layer. Numerical claims require the active configuration. |
| [Inferno](https://thunderstore.io/c/riskofrain2/p/TechDebtCollector/Inferno/) and [Downpour](https://thunderstore.io/c/riskofrain2/p/TechDebtCollector/Downpour/) | Difficulty overlays. No universal attack or stat text added for their difficulty-specific changes. |
| [RiskOfRamen](https://thunderstore.io/c/riskofrain2/p/RKellin21/RiskOfRamen/) | Item expansion. No hostile body or elite registration was identified in the installed content. |

The Rushrum gap above was resolved. Coil Golem coverage is limited to its verified burrowing behavior. Unknown hostile body IDs still use the installed skill descriptions or the stats fallback. The audit does not establish which registered prefabs can spawn in a run.
