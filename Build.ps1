param(
    [Parameter(Mandatory=$true)][string]$ReferenceDirectory,
    [string]$OutputDirectory = (Join-Path $PSScriptRoot 'dist'),
    [switch]$NoRestore
)
$ErrorActionPreference='Stop'
$reference=[IO.Path]::GetFullPath($ReferenceDirectory)
if (!(Test-Path -LiteralPath (Join-Path $reference 'LookingGlass.dll'))) { throw 'Supply a directory containing LookingGlass.dll 1.16.3.' }
$project=Join-Path $PSScriptRoot 'src/LookingGlassExtensions.csproj'
if (!$NoRestore) {
    & dotnet restore $project --locked-mode "-p:ReferenceDirectory=$reference"
    if ($LASTEXITCODE -ne 0) { throw 'Restore failed.' }
}
& dotnet build $project -c Release --no-restore "-p:ReferenceDirectory=$reference"
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
$stage=Join-Path $PSScriptRoot ('work/package-'+[Guid]::NewGuid().ToString('N'))
$plugin=Join-Path $stage 'plugins/LookingGlassExtensions'
[IO.Directory]::CreateDirectory($plugin) | Out-Null
foreach($name in 'README.md','CHANGELOG.md','manifest.json','LICENSE','icon.png') { Copy-Item -LiteralPath (Join-Path $PSScriptRoot $name) -Destination $stage }
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'src/bin/Release/netstandard2.1/LookingGlassExtensions.dll') -Destination $plugin
$source=Join-Path $stage 'Source'
[IO.Directory]::CreateDirectory($source) | Out-Null
foreach($name in 'Build.ps1','Verify.ps1','NuGet.Config','README.md','CHANGELOG.md','manifest.json','LICENSE','icon.png') { Copy-Item -LiteralPath (Join-Path $PSScriptRoot $name) -Destination $source }
foreach($name in 'src','tests','docs') {
    $destination=Join-Path $source $name
    [IO.Directory]::CreateDirectory($destination) | Out-Null
    Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot $name) -File | Copy-Item -Destination $destination
}
$manifest=Get-Content -LiteralPath (Join-Path $stage 'manifest.json') -Raw | ConvertFrom-Json
if($manifest.description.Length -gt 250 -or $manifest.name -notmatch '^[A-Za-z0-9_]+$' -or $manifest.dependencies.Count -ne 2) { throw 'Invalid manifest.' }
$icon=[IO.File]::ReadAllBytes((Join-Path $stage 'icon.png'))
if([BitConverter]::ToString($icon[0..7]) -ne '89-50-4E-47-0D-0A-1A-0A' -or [BitConverter]::ToString($icon[16..23]) -ne '00-00-01-00-00-00-01-00') { throw 'Expected 256 x 256 PNG icon.' }
[IO.Directory]::CreateDirectory([IO.Path]::GetFullPath($OutputDirectory)) | Out-Null
$zip=Join-Path ([IO.Path]::GetFullPath($OutputDirectory)) ('LookingGlassExtensions-'+$manifest.version_number+'.zip')
Add-Type -AssemblyName System.IO.Compression.FileSystem
if(Test-Path -LiteralPath $zip) { Remove-Item -LiteralPath $zip }
[IO.Compression.ZipFile]::CreateFromDirectory($stage,$zip)
$archive=[IO.Compression.ZipFile]::OpenRead($zip)
try {
    $entries=@($archive.Entries | ForEach-Object {$_.FullName.Replace('\','/')})
    foreach($name in 'manifest.json','README.md','CHANGELOG.md','icon.png','plugins/LookingGlassExtensions/LookingGlassExtensions.dll','Source/Build.ps1','Source/src/packages.lock.json') {
        if($entries -cnotcontains $name){throw "Missing entry: $name"}
    }
    if(@($entries | Where-Object {$_ -like '*.dll'}).Count -ne 1) {throw 'Only the addon DLL may be shipped.'}
    if(@($entries | Where-Object {$_ -match '(^|/)(bin|obj|refs)/|\.pdb$'}).Count -gt 0) {throw 'Unexpected intermediate or upstream payload.'}
} finally { $archive.Dispose() }
Get-FileHash -LiteralPath $zip -Algorithm SHA256
Write-Output "Validated package: $zip"
