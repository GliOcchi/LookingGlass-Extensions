param([string]$QualityItemsSource,[string]$ReferenceDirectory,[switch]$NoRestore,[string]$GameAssembly,[string]$MoreQualityAssembly,[string]$SquaredAssembly,[string]$InstalledPluginsDirectory)
$ErrorActionPreference='Stop'
$project=Join-Path $PSScriptRoot 'tests/Verification.csproj'
if(!$NoRestore) {
    & dotnet restore $project --locked-mode
    if($LASTEXITCODE -ne 0){throw 'Verification restore failed.'}
}
& dotnet build $project -c Release --no-restore
if($LASTEXITCODE -ne 0){throw 'Verification build failed.'}
$test=Join-Path $PSScriptRoot 'tests/bin/Release/net8.0/Verification.dll'
if($QualityItemsSource -and $ReferenceDirectory) {
    $addon=Join-Path $PSScriptRoot 'src/bin/Release/netstandard2.1/LookingGlassExtensions.dll'
    & dotnet $test ([IO.Path]::GetFullPath($QualityItemsSource)) $addon ([IO.Path]::GetFullPath($ReferenceDirectory))
} else { & dotnet $test }
if($LASTEXITCODE -ne 0){throw 'Verification failed.'}
if($MoreQualityAssembly) {
    if(!$ReferenceDirectory){throw 'MoreQuality verification needs ReferenceDirectory.'}
    $evidence=@('--more-quality',([IO.Path]::GetFullPath($MoreQualityAssembly)),(Join-Path $ReferenceDirectory 'ItemQualities.dll'),(Join-Path $ReferenceDirectory 'Starstorm2.dll'),(Join-Path $ReferenceDirectory 'LookingGlass.dll'))
    if($SquaredAssembly){$evidence+=([IO.Path]::GetFullPath($SquaredAssembly))}
    & dotnet $test @evidence
    if($LASTEXITCODE -ne 0){throw 'MoreQuality/Squared binary audit failed.'}
}
if($GameAssembly) {
    & dotnet $test --runtime-access ([IO.Path]::GetFullPath($GameAssembly)) (Join-Path $PSScriptRoot 'src/bin/Release/netstandard2.1/LookingGlassExtensions.dll')
    if($LASTEXITCODE -ne 0){throw 'Real game assembly access verification failed.'}
}

if($InstalledPluginsDirectory) {
    & dotnet $test --installed-content ([IO.Path]::GetFullPath($InstalledPluginsDirectory)) (Join-Path $PSScriptRoot 'src')
    if($LASTEXITCODE -ne 0){throw 'Installed content schema/coefficient audit failed.'}
}
