# Infini Package Layout

Each folder maps to one Thunderstore/r2modman package.

- `InfiniCore` is the shared dependency package.
- Individual `Infini*` mod packages depend on `nainf-InfiniCore-0.1.0`.
- Runtime packaging should include each mod DLL plus its `manifest.json`, `README.md`, and `icon.png`.
- `InfiniCore` should include `InfiniCore.dll` and the shared `REPOSuite.Core.dll` library.
