param(
    [string]$OutputDirectory
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
$manifestPath = Join-Path $PSScriptRoot "manifest.json"
$dllPath = Join-Path $root "bin\QuickRemoteStorageBox.dll"
$iconPath = Join-Path $PSScriptRoot "icon.png"

if (-not (Test-Path $manifestPath)) { throw "manifest.json not found: $manifestPath" }
if (-not (Test-Path $iconPath)) { throw "icon.png not found: $iconPath" }
if (-not (Test-Path $dllPath)) { throw "Plugin DLL missing. Run .\build.ps1 first." }

$manifest = Get-Content $manifestPath -Raw -Encoding UTF8 | ConvertFrom-Json
if ($manifest.name -notmatch '^[A-Za-z0-9_]{1,128}$') {
    throw "Invalid manifest name. Use only letters, numbers and underscores (max 128)."
}
if ($manifest.version_number -notmatch '^\d+\.\d+\.\d+$') {
    throw "Invalid version_number. Expected Major.Minor.Patch."
}
if ([string]::IsNullOrWhiteSpace([string]$manifest.description) -or ([string]$manifest.description).Length -gt 250) {
    throw "manifest description must be non-empty and at most 250 characters."
}
if ($manifest.dependencies -isnot [array]) {
    throw "manifest dependencies must be an array."
}
foreach ($dependency in $manifest.dependencies) {
    if ([string]$dependency -notmatch '^[A-Za-z0-9_]+-[A-Za-z0-9_]+-\d+\.\d+\.\d+$') {
        throw "Invalid dependency string: $dependency"
    }
}

$pluginSource = Get-Content (Join-Path $root "src\Plugin.cs") -Raw -Encoding UTF8
if ($pluginSource -notmatch 'public const string Version = "([^"]+)"') {
    throw "Could not read Plugin.Version from src/Plugin.cs."
}
$pluginVersion = $Matches[1]
if ($pluginVersion -ne $manifest.version_number) {
    throw "Manifest version $($manifest.version_number) does not match Plugin.Version $pluginVersion."
}

Add-Type -AssemblyName System.Drawing
$icon = [System.Drawing.Image]::FromFile($iconPath)
try {
    if ($icon.Width -ne 256 -or $icon.Height -ne 256) {
        throw "icon.png must be exactly 256x256; got $($icon.Width)x$($icon.Height)."
    }
    if ($icon.RawFormat.Guid -ne [System.Drawing.Imaging.ImageFormat]::Png.Guid) {
        throw "icon.png must be a PNG file."
    }
}
finally {
    $icon.Dispose()
}

$outDir = if ($OutputDirectory) { $OutputDirectory } else { Join-Path $root "dist" }
New-Item -ItemType Directory -Path $outDir -Force | Out-Null

$stage = Join-Path $root "obj\thunderstore-package"
if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
New-Item -ItemType Directory -Path (Join-Path $stage "BepInEx\plugins\QuickRemoteStorageBox") -Force | Out-Null

Copy-Item $manifestPath (Join-Path $stage "manifest.json") -Force
Copy-Item $iconPath (Join-Path $stage "icon.png") -Force
Copy-Item (Join-Path $PSScriptRoot "README.md") (Join-Path $stage "README.md") -Force
Copy-Item (Join-Path $PSScriptRoot "CHANGELOG.md") (Join-Path $stage "CHANGELOG.md") -Force
Copy-Item (Join-Path $root "LICENSE") (Join-Path $stage "LICENSE") -Force
Copy-Item (Join-Path $root "THIRD-PARTY-NOTICES.md") (Join-Path $stage "THIRD-PARTY-NOTICES.md") -Force
Copy-Item $dllPath (Join-Path $stage "BepInEx\plugins\QuickRemoteStorageBox\QuickRemoteStorageBox.dll") -Force

$zipPath = Join-Path $outDir ("{0}-{1}.zip" -f $manifest.name, $manifest.version_number)
if (Test-Path $zipPath) { Remove-Item $zipPath -Force }
Compress-Archive -Path (Join-Path $stage "*") -DestinationPath $zipPath -CompressionLevel Optimal -Force

Write-Host "Thunderstore package: $zipPath"
Write-Host ("DLL SHA-256: " + (Get-FileHash $dllPath -Algorithm SHA256).Hash)
Write-Host ("ZIP SHA-256: " + (Get-FileHash $zipPath -Algorithm SHA256).Hash)
