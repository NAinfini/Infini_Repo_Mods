# Contributing to Infini Repo Mods

## Prerequisites

- .NET SDK 8+
- R.E.P.O. installed via Steam
- r2modman with BepInExPack `5.4.2305` cached locally
- 7-Zip (for Thunderstore zip creation)

## Repository Structure

```
src/InfiniCore/          # Shared core library (logging, HUD, reflection)
src/mods/<ModName>/      # Individual mod source projects
packaging/<ModName>/     # Thunderstore metadata (manifest.json, icon.png, README.md)
mods/<ModName>/          # Distribution-ready packages (metadata + plugins/DLL)
dist/                    # Thunderstore-ready zip files for upload
scripts/                 # Build and packaging scripts
```

## Build

```powershell
dotnet build REPOSuite.sln --configuration Release
```

All mods compile to `src/mods/<ModName>/bin/Release/net48/<ModName>.dll`.
InfiniCore compiles to `src/InfiniCore/bin/Release/net48/InfiniCore.dll`.

## Adding a New Mod

1. Create the project under `src/mods/<ModName>/`.
2. Add a `<ProjectReference>` to `InfiniCore` in the `.csproj`.
3. Add `[BepInDependency(InfiniCorePlugin.PluginGuid)]` to the plugin class.
4. Create `packaging/<ModName>/` with:
   - `manifest.json` — must include `NAinfini-InfiniCore-<version>` in dependencies.
   - `icon.png` — exactly 256x256 PNG.
   - `README.md` — mod description for Thunderstore.
5. Add the project to `REPOSuite.sln`.

## Version Management

Every mod has a version defined in **two places** that must stay in sync:

| Location | Example |
|----------|---------|
| Plugin source: `PluginVersion` constant | `public const string PluginVersion = "0.1.0";` |
| Package metadata: `manifest.json` | `"version_number": "0.1.0"` |

**Before creating a Thunderstore zip for upload**, always verify versions match.
The packaging script (`scripts/package-infini.ps1`) runs this check automatically
and will error if a mismatch is found.

When bumping a version:
1. Update `PluginVersion` in the plugin `.cs` file.
2. Update `version_number` in `packaging/<ModName>/manifest.json`.
3. Update `version_number` in `mods/<ModName>/manifest.json`.
4. If updating InfiniCore, also update the dependency version in every mod's `manifest.json`.

## Packaging for Thunderstore

```powershell
# Full build + package + zip
./scripts/package-infini.ps1 -Configuration Release -Zip
```

This will:
1. Build the entire solution.
2. Verify plugin DLL version matches `manifest.json` for each mod.
3. Copy metadata + DLLs into `artifacts/packages/<ModName>/`.
4. Create upload-ready zips in `artifacts/packages/`.

### Manual Packaging

```powershell
# Build
dotnet build REPOSuite.sln --configuration Release

# Copy DLLs to mods/
cp src/mods/<ModName>/bin/Release/net48/<ModName>.dll mods/<ModName>/plugins/

# Create zip (from mods/<ModName>/ directory)
7z a dist/NAinfini-<ModName>-<version>.zip manifest.json icon.png README.md plugins/
```

### Thunderstore Upload Checklist

- [ ] Solution builds with 0 errors, 0 warnings
- [ ] Plugin `PluginVersion` matches `manifest.json` `version_number`
- [ ] `icon.png` is exactly 256x256 PNG
- [ ] `README.md` exists and is not empty
- [ ] `manifest.json` has all required fields (name, version_number, website_url, description, dependencies)
- [ ] `manifest.json` description is under 250 characters
- [ ] Zip contains only: `manifest.json`, `icon.png`, `README.md`, `plugins/<ModName>.dll`
- [ ] No third-party DLLs bundled in the zip (triggers automated rejection)
- [ ] Upload InfiniCore before any mod that depends on it

## Deploying to r2modman (Local Testing)

```powershell
$r2 = "$env:APPDATA\r2modmanPlus-local\REPO\profiles\Default2\BepInEx\plugins"
cp mods/<ModName>/plugins/<ModName>.dll $r2\NAinfini-<ModName>\<ModName>.dll
cp mods/<ModName>/manifest.json $r2\NAinfini-<ModName>\manifest.json
```

Delete the corresponding `.cfg` file in `BepInEx/config/` if you changed default config values,
so BepInEx regenerates it with the new defaults.

## Code Conventions

- All mods use `InfiniLog` for logging (via `InfiniCorePlugin.CreateLog()`).
- Use `SafeAccessTools.SafeFieldRef` for private field access — never raw `AccessTools.FieldRefAccess`.
- Every Harmony patch must be wrapped in try-catch. Prefix patches must fail-open (return `true`).
- UI must use `InfiniHud` (Canvas-based) — never IMGUI.
- See `.trellis/spec/backend/` and `.trellis/spec/frontend/` for detailed guidelines.
