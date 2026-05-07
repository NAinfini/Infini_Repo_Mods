# Infini Package Layout

Each folder maps to one Thunderstore/r2modman package.

- `InfiniCore` is the shared dependency package and depends on InfiniConfig for in-game BepInEx config editing.
- Individual `Infini*` mod packages depend on `nainf-InfiniCore-0.1.0`.
- Runtime packaging includes each mod DLL plus its `manifest.json`, `README.md`, and `icon.png`.
- `InfiniCore` should include `InfiniCore.dll` and the shared `REPOSuite.Core.dll` library.

Build package folders:

```powershell
./scripts/package-infini.ps1 -Configuration Release
```

Build package folders and zip files:

```powershell
./scripts/package-infini.ps1 -Configuration Release -Zip
```
