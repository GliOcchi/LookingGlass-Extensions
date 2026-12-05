# Reproduce the build

Use .NET SDK 8 or later (SDK 8.0.427 was used for this build) and PowerShell. The plugin targets netstandard2.1. Risk of Rain 2 is not launched by these steps.

1. Obtain LookingGlass 1.16.3 from its official Thunderstore package. Place its `LookingGlass.dll` in a local directory, such as `refs/`. This dependency is deliberately not bundled here.
2. From the extracted `Source/` directory, run:

```powershell
./Build.ps1 -ReferenceDirectory ./refs
./Verify.ps1
```

Build.ps1 restores the locked package graph, compiles Release and produces `dist/LookingGlassExtensions-0.4.0.zip`. It packages only our DLL, documentation, original icon and our source. The source is included as ordinary files under `Source/`; it does not include build caches or third-party binaries.

Network access is required for the first NuGet restore. `-NoRestore` is available after restoring. Do not suppress restore or security warnings silently: this environment could not reach NuGet vulnerability endpoints during the final offline verification, although compilation and verification succeeded using previously restored packages. The 0.4.0 addon and test builds had zero errors and three NU1900 warnings each; the online vulnerability audit could not complete.

## Full evidence audit

For binary-schema and source-vector checks, additionally place the exact published `HunkMod.dll`, `ItemQualities.dll`, `Starstorm2.dll` and `LookingGlass.dll` in the reference directory. Obtain the Quality source at the commit in AUDIT.md. Then:

```powershell
./Verify.ps1 -ReferenceDirectory ./refs -QualityItemsSource ../RoR2_ItemQualities/ItemQualities/Assets/ItemQualities/Scripts/Items
```

The default test run checks pure calculations and rendering. The full run additionally compares linear quality coefficients with source expressions and checks the upstream schema and HUNK baselines. Coefficient equality alone does not prove semantic correctness; AUDIT.md records the separate implementation review. Version guards and static checks cannot prove that a hook works in game.

For local development, `dotnet build src -c Release -p:ReferenceDirectory=<absolute-directory>` also works. The runtime dependency is LookingGlass, not the test tools or source repositories.

## Legacy MoreQuality 0.1.0 / Squared binary audit

Supply your own installed optional binaries; they are not redistributed:

```powershell
./Verify.ps1 -ReferenceDirectory ./refs -MoreQualityAssembly 'path/to/MoreQuality.dll' -SquaredAssembly 'path/to/StarstormSquared-1.9.1.dll'
```

The MoreQuality audit checks all four-tier vectors against actual binary initializers, registered family coverage and the reflected runtime schema. The optional Squared argument additionally checks the inspected 1.9.1 item/configuration fixtures. See MOREQUALITY.md for source hashes, semantic audit and limits.

## Actual runtime access check (game assembly)

The NuGet game reference is publicized and can permit compilation of field access that the real game's CLR rejects. After compiling, additionally run against the installed, unmodified game DLL:

```powershell
./Verify.ps1 -GameAssembly 'E:/Programas/Steam/steamapps/common/Risk of Rain 2/Risk of Rain 2_Data/Managed/RoR2.dll'
```

Use your own game installation path. The tool reads assembly metadata without launching the game or redistributing its DLL. It checks direct RoR2 field references against real visibility, confirms the token-table privacy fixture/public setter, and verifies that the corrected buff module has no direct access to the private table. The 0.2.10 DLL is a negative control: it must fail with Language.stringsByToken identified as illegal. These checks complement, rather than replace, runtime testing.

For MoreQuality **0.3.3** and the new installed-content modules, use `-InstalledPluginsDirectory` as described in [CONTENT-AUDIT.md](CONTENT-AUDIT.md); do not pass the modern DLL to the legacy 0.1.0 binary audit.
