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

$coreDll = Join-Path $repoRoot "src/InfiniCore/bin/$Configuration/net48/InfiniCore.dll"
$sharedCoreDll = Join-Path $repoRoot "src/REPOSuite.Core/bin/$Configuration/netstandard2.0/REPOSuite.Core.dll"
$menuLibDll = Join-Path $repoRoot "src/InfiniMenuLib/bin/$Configuration/net48/InfiniMenuLib.dll"
$configDll = Join-Path $repoRoot "src/InfiniConfig/bin/$Configuration/net48/InfiniConfig.dll"
Copy-PackageFiles -PackageName "InfiniMenuLib" -DllPaths @($menuLibDll)
Copy-PackageFiles -PackageName "InfiniConfig" -DllPaths @($configDll)
Copy-PackageFiles -PackageName "InfiniCore" -DllPaths @($coreDll, $sharedCoreDll)

Get-ChildItem -Path $modsRoot -Directory | Sort-Object Name | ForEach-Object {
    $packageName = $_.Name
    $dllPath = Join-Path $_.FullName "bin/$Configuration/net48/$packageName.dll"
    Copy-PackageFiles -PackageName $packageName -DllPaths @($dllPath)
}

Write-Host "Packages written to $outputRoot"
