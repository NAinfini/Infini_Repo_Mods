param(
    [string]$Configuration = "Release",
    [string]$OutputDirectory = "artifacts/packages",
    [switch]$Zip
)

$ErrorActionPreference = "Stop"

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
$outputRoot = Join-Path $repoRoot $OutputDirectory
$modsRoot = Join-Path $repoRoot "src/mods"
$packagingRoot = Join-Path $repoRoot "packaging"

dotnet build (Join-Path $repoRoot "REPOSuite.sln") -c $Configuration

New-Item -ItemType Directory -Force $outputRoot | Out-Null

function Get-ManifestVersion {
    param([string]$ManifestPath)
    $json = Get-Content -Path $ManifestPath -Raw | ConvertFrom-Json
    return $json.version_number
}

function Get-PluginVersion {
    param([string]$SourceDir)
    $pluginFiles = Get-ChildItem -Path $SourceDir -Filter "*Plugin.cs" -File -Recurse
    foreach ($file in $pluginFiles) {
        $content = Get-Content -Path $file.FullName -Raw
        if ($content -match 'PluginVersion\s*=\s*"([^"]+)"') {
            return $matches[1]
        }
    }
    return $null
}

function Assert-VersionMatch {
    param(
        [string]$PackageName,
        [string]$SourceDir,
        [string]$ManifestPath
    )

    if (-not (Test-Path $ManifestPath)) {
        throw "Missing manifest.json for $PackageName"
    }

    $manifestVersion = Get-ManifestVersion -ManifestPath $ManifestPath
    $pluginVersion = Get-PluginVersion -SourceDir $SourceDir

    if ($null -eq $pluginVersion) {
        Write-Warning "Could not extract PluginVersion from source for $PackageName — skipping version check"
        return
    }

    if ($manifestVersion -ne $pluginVersion) {
        throw "VERSION MISMATCH for $PackageName: manifest.json=$manifestVersion, PluginVersion=$pluginVersion. Update both before packaging."
    }

    Write-Host "  [OK] $PackageName v$pluginVersion" -ForegroundColor Green
}

function Copy-PackageFiles {
    param(
        [string]$PackageName,
        [string[]]$DllPaths
    )

    $metadataRoot = Join-Path $packagingRoot $PackageName
    if (-not (Test-Path $metadataRoot)) {
        throw "Missing packaging metadata for $PackageName"
    }

    $packageRoot = Join-Path $outputRoot $PackageName
    $pluginsRoot = Join-Path $packageRoot "plugins"
    if (Test-Path $packageRoot) {
        Remove-Item -LiteralPath $packageRoot -Recurse -Force
    }

    New-Item -ItemType Directory -Force $pluginsRoot | Out-Null

    foreach ($fileName in @("manifest.json", "README.md", "icon.png")) {
        $source = Join-Path $metadataRoot $fileName
        if (Test-Path $source) {
            Copy-Item -LiteralPath $source -Destination (Join-Path $packageRoot $fileName) -Force
        } else {
            throw "Missing required $fileName for $PackageName"
        }
    }

    foreach ($dllPath in $DllPaths) {
        if (-not (Test-Path $dllPath)) {
            throw "Missing built DLL for $PackageName`: $dllPath"
        }

        Copy-Item -LiteralPath $dllPath -Destination $pluginsRoot -Force
    }

    if ($Zip) {
        $zipPath = Join-Path $outputRoot "$PackageName.zip"
        if (Test-Path $zipPath) {
            Remove-Item -LiteralPath $zipPath -Force
        }

        Compress-Archive -Path (Join-Path $packageRoot "*") -DestinationPath $zipPath
    }
}

function Assert-PackageOutput {
    param(
        [string]$PackageName
    )

    $packageRoot = Join-Path $outputRoot $PackageName
    $pluginsRoot = Join-Path $packageRoot "plugins"
    if (-not (Test-Path $packageRoot)) {
        throw "Package output missing for $PackageName"
    }

    foreach ($fileName in @("manifest.json", "README.md", "icon.png")) {
        if (-not (Test-Path (Join-Path $packageRoot $fileName))) {
            throw "Package output for $PackageName is missing $fileName"
        }
    }

    if (-not (Test-Path $pluginsRoot) -or -not (Get-ChildItem -Path $pluginsRoot -Filter "*.dll" -File)) {
        throw "Package output for $PackageName has no plugin DLLs"
    }

    if ($Zip -and -not (Test-Path (Join-Path $outputRoot "$PackageName.zip"))) {
        throw "Package zip missing for $PackageName"
    }
}

# --- Version verification pass ---
Write-Host "`nVerifying versions..." -ForegroundColor Cyan

$coreSourceDir = Join-Path $repoRoot "src/InfiniCore"
$coreManifest = Join-Path $packagingRoot "InfiniCore/manifest.json"
Assert-VersionMatch -PackageName "InfiniCore" -SourceDir $coreSourceDir -ManifestPath $coreManifest

Get-ChildItem -Path $modsRoot -Directory | Sort-Object Name | ForEach-Object {
    $packageName = $_.Name
    $sourceDir = $_.FullName
    $manifestPath = Join-Path $packagingRoot "$packageName/manifest.json"
    Assert-VersionMatch -PackageName $packageName -SourceDir $sourceDir -ManifestPath $manifestPath
}

Write-Host "All versions verified.`n" -ForegroundColor Green

# --- Package InfiniCore (no third-party DLLs) ---
$coreDll = Join-Path $repoRoot "src/InfiniCore/bin/$Configuration/net48/InfiniCore.dll"
Copy-PackageFiles -PackageName "InfiniCore" -DllPaths @($coreDll)

# --- Package each mod ---
Get-ChildItem -Path $modsRoot -Directory | Sort-Object Name | ForEach-Object {
    $packageName = $_.Name
    $dllPath = Join-Path $_.FullName "bin/$Configuration/net48/$packageName.dll"
    Copy-PackageFiles -PackageName $packageName -DllPaths @($dllPath)
}

# --- Validate all outputs ---
Get-ChildItem -Path $packagingRoot -Directory | Sort-Object Name | ForEach-Object {
    Assert-PackageOutput -PackageName $_.Name
}

Write-Host "Packages written to $outputRoot"
