# REPO EndScreen

REPO EndScreen is a planned BepInEx mod for R.E.P.O. that adds an end-of-level summary screen for team and per-player performance.

## Planned Stats

- Damage done to enemies per player
- Enemies killed per player
- Valuables extracted per player once reliable attribution is verified
- Value lost per player from damaged valuables/items
- Deaths per player
- Damage taken per player
- Total valuables count
- Time spent in level

## Design Rules

- Track only stats backed by reliable game events or state.
- Do not guess player attribution when the game does not expose it.
- Show unsupported or team-only stats explicitly during development.
- Fail visibly during development when required hooks cannot be found.

## Suggested Future Stats

- Extraction success or failure
- Most valuable item extracted
- Team total value extracted
- Team total value lost
- Revives performed per player, if reliably exposed
- Quota or target completion, if exposed by game state

## Modding Target

- Game: R.E.P.O.
- Loader: BepInEx
- Manager: r2modman
- Package style: Thunderstore-compatible mod package

## r2modman / Thunderstore Notes

Release archives include the plugin DLL, `manifest.json`, `README.md`, and `icon.png`.

Do not commit local r2modman profile folders or copied game/BepInEx runtime files.

## Development Status

This repository now contains the initial suite foundation:

- `REPOSuite.Core`: shared module metadata, registry, logger, and debug report primitives.
- `REPOSuite.Plugin`: BepInEx plugin shell that registers suite module descriptors and installs verified gameplay patches.
- `REPOSuite.Core.Tests`: xUnit coverage for core behavior.

Runtime-implemented modules:

- Health Regen
- Stamina Regen
- Shared Health Packs
- Revive Head
- Flashlight QoL
- Extraction Control
- Performance Guard
- Safe Zone Protection
- Shop Improvements
- Shared Team Upgrades
- More Players
- End Screen Summary
- Shrink Cart
- Ping System
- Spectator Tools
- Team Status HUD

Diagnostic / reserved packages:

- Death Chat: text chat is already supported by R.E.P.O.; dead voice routing is reserved.
- Inventory / Carry QoL: policy/config package is buildable; live inventory sync patches are reserved.
- Late Join: package is buildable; live host-state sync is reserved.

Reserved gameplay hooks are intentionally disabled until R.E.P.O. 0.4 method names and multiplayer state behavior are verified.

## Infini Package Layout

The repo is moving toward individual Thunderstore packages under the Infini series:

- `InfiniCore`: shared required dependency.
- `InfiniHealthRegen`: standalone health regeneration mod.
- `InfiniStaminaRegen`: standalone stamina regeneration mod.
- `InfiniSharedHealthPacks`: standalone shared health pack healing mod.
- `InfiniReviveHead`: standalone death-head revive mod.
- `InfiniFlashlightQol`: standalone flashlight tuning mod.
- `InfiniExtractionControl`: standalone extraction confirmation mod.
- `InfiniPerformanceGuard`: standalone diagnostics and join watchdog mod.
- `InfiniSafeZoneProtection`: standalone safe-zone player damage protection mod.
- `InfiniSharedTeamUpgrades`: standalone team upgrade tracker/snapshot mod.
- `InfiniShopImprovements`: standalone configurable shop stock/price mod.
- `InfiniMorePlayers`: standalone lobby cap mod.
- `InfiniEndScreenSummary`: standalone reliable stat tracker/log summary mod.
- `InfiniShrinkCart`: standalone smooth valuable scaling and Cart Guard mod.
- `InfiniPingSystem`: standalone built-in item Ping Plus mod.
- `InfiniSpectatorTools`: standalone spectator name and camera tuning helpers.
- `InfiniDeathChat`: standalone diagnostic package; text chat is already allowed by the game, voice routing is reserved.
- `InfiniInventoryCarryQol`: standalone diagnostic package for inventory policy; live sync patches are reserved.
- `InfiniLateJoin`: standalone diagnostic package; late-join runtime patching is reserved.
- `InfiniTeamStatusHud`: standalone compact known-state HUD package.

Package metadata lives in `packaging/<PackageName>/`. Individual mod projects live in `src/mods/<PackageName>/`.

The existing `REPOSuite.Plugin` remains as a development bundle while each implemented module is split into a standalone `Infini*` package.

## Build

Requirements:

- .NET SDK 8+
- r2modman R.E.P.O. profile with BepInExPack `5.4.2305` cached locally

Commands:

```powershell
dotnet test REPOSuite.sln
dotnet build REPOSuite.sln
./scripts/package-infini.ps1 -Configuration Release -Zip
```

The plugin project currently references BepInEx from the local r2modman cache and does not copy builds into the game profile automatically.

## Verified Local Game Build

- R.E.P.O. Steam app: `3241660`
- Installed build ID: `23128331`
- Game path: `D:\SteamLibrary\steamapps\common\REPO`
- Managed assembly: `D:\SteamLibrary\steamapps\common\REPO\REPO_Data\Managed\Assembly-CSharp.dll`

Gameplay modules must be implemented one verified hook at a time against the current `Assembly-CSharp.dll`. Do not add broad reflection fallbacks or guessed patches.
