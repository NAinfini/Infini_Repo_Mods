# Infini Repo Mods

BepInEx mod suite for R.E.P.O. — download individual mods from the [Releases](https://github.com/NAinfini/Infini_Repo_Mods/releases) page.

## Mods

| Mod | Description | Host-only? |
|-----|-------------|------------|
| **InfiniCore** | Shared core library — logging, HUD, runtime host, safe reflection. Required by all mods. | N/A |
| **InfiniHealthRegen** | Passive health regeneration with configurable rate and damage delay. | No |
| **InfiniStaminaRegen** | Passive stamina regeneration with configurable rate and sprint delay. | No |
| **InfiniReviveHead** | Auto-revive dead players when their head reaches the truck or extraction point. | Host |
| **InfiniFlashlightQol** | Configurable flashlight brightness and range multipliers. | No |
| **InfiniSafeZoneProtection** | Prevent player damage and valuable loss inside truck and extraction zones. | Host |
| **InfiniSharedTeamUpgrades** | Share upgrades across the whole team when one player buys. Syncs late joiners. | Host |
| **InfiniShopImprovements** | Configurable shop stock, upgrade pricing, and team purchase summary HUD. | Host |
| **InfiniMorePlayers** | :warning: **Broken** — Increase the lobby player cap up to 16 players. Currently causes lobby hang. | Host |
| **InfiniEndScreenSummary** | Detailed end-of-level stats summary with kills, damage, loot, and time. | No |
| **InfiniShrinkCart** | Shrink valuables in the C.A.R.T., protect their value, and instakill enemies. | Host |
| **InfiniPingSystem** | Networked world ping system with radial wheel, typed markers, and audio cues. | All |
| **InfiniEnemyOrbs** | Increases enemy orb drops so more players can share the loot. Scales with player count. | Host |

## Installation

1. Install [BepInEx 5](https://thunderstore.io/c/repo/p/BepInEx/BepInExPack/) via r2modman.
2. Download the mod zips from the [Releases](https://github.com/NAinfini/Infini_Repo_Mods/releases) page.
3. **Install InfiniCore first** — every other mod depends on it.
4. Extract each zip into your r2modman profile's `BepInEx/plugins/` folder, or import the zip directly through r2modman.

## Build from Source

Requirements:
- .NET SDK 8+
- R.E.P.O. installed via Steam
- r2modman with BepInExPack `5.4.2305` cached locally

```powershell
dotnet build REPOSuite.sln --configuration Release
./scripts/package-infini.ps1 -Configuration Release -Zip
```

See [CONTRIBUTING.md](CONTRIBUTING.md) for full development and packaging instructions.

## Repository Structure

```
src/InfiniCore/          # Shared core library
src/mods/<ModName>/      # Individual mod source projects
packaging/<ModName>/     # Thunderstore metadata (manifest, icon, README)
mods/<ModName>/          # Distribution-ready packages
scripts/                 # Build and packaging scripts
```

## Compatibility

- R.E.P.O. v0.4.0+
- BepInEx 5.4.2305
