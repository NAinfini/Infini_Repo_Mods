# InfiniReviveHead

Auto-revive dead players when their death head reaches the truck or extraction point.

## Overview

InfiniReviveHead gives your team a way to bring back fallen players without waiting for the next level. Carry a teammate's death head to the truck or any extraction zone, and they will be revived automatically and teleported to a safe spawn point. No buttons, no timers -- just deliver the head and they're back in the game.

## Features

- **Truck Revival** -- Bringing a death head into the truck zone triggers an instant revive
- **Extraction Revival** -- Death heads reaching an extraction point also trigger a revive
- **Safe Teleport** -- Revived players spawn at the zone's designated safety point to prevent falling through the map
- **Double-Revive Prevention** -- Each death head is tracked so it can only trigger one revive
- **Host-Only Logic** -- All revive checks run on the master client to prevent conflicts and duplicate revives

## Configuration

| Setting | Default | Range | Description |
|---------|---------|-------|-------------|
| `Enabled` | `true` | -- | Master toggle for the mod |
| `ReviveInTruck` | `true` | -- | Allow revival when the head enters the truck zone |
| `ReviveInExtraction` | `true` | -- | Allow revival when the head enters an extraction zone |

## How It Works

The mod patches `PlayerDeathHead.Update` to check every frame whether the death head is inside a truck or extraction zone. Zone detection uses the game's built-in `RoomVolumeCheck` system. When a head enters a qualifying zone and the local client is the master (via `SemiFunc.IsMasterClientOrSingleplayer`), the mod calls the game's revive logic, then teleports the revived player to `TruckSafetySpawnPoint` or the extraction point's `safetySpawn` transform. A `HashSet` of already-revived head instances prevents the same head from triggering multiple revives.

## Compatibility

- **Host-only** -- Only the host needs the mod; revive commands are sent via the game's existing network calls
- No custom networking; relies on the game's built-in revive RPC
- Compatible with R.E.P.O. 0.4.0+

## Requirements

- [InfiniCore](https://thunderstore.io/c/repo/p/NAinfini/InfiniCore/)
