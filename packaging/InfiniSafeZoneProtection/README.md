# InfiniSafeZoneProtection

Prevent player damage and valuable value loss inside the truck and extraction zones.

## Overview

InfiniSafeZoneProtection makes safe zones actually safe. While you or your valuables are inside the truck or an extraction zone, all incoming damage is blocked. No more losing health to a stray enemy swing at the truck door, and no more watching your haul lose value from physics collisions during extraction. A HUD indicator lets you know when protection is active.

## Features

- **Player Damage Blocking** -- All damage to the local player is cancelled while inside a protected zone
- **Valuable Protection** -- Valuables inside safe zones are shielded from impact damage that would reduce their value
- **HUD Indicator** -- A "PROTECTED" indicator appears on screen when you are inside a safe zone
- **Independent Zone Toggles** -- Truck and extraction zone protection can be enabled or disabled separately
- **Non-Intrusive** -- Protection only applies inside valid safe zones; normal gameplay resumes immediately on exit

## Configuration

| Setting | Default | Range | Description |
|---------|---------|-------|-------------|
| `Enabled` | `true` | -- | Master toggle for the mod |
| `ProtectTruck` | `true` | -- | Block player damage while inside the truck |
| `ProtectExtraction` | `true` | -- | Block player damage while inside extraction zones |
| `ProtectValuables` | `true` | -- | Prevent valuables from losing value to impact damage in safe zones |
| `ShowProtectionIndicator` | `true` | -- | Show a HUD indicator when the player is protected |

## How It Works

The mod patches `PlayerHealth` damage methods to intercept incoming damage calls. When the local player is inside a truck or extraction zone (detected via the game's `RoomVolumeCheck` system), the damage is cancelled before it is applied. Valuable protection works by patching `PhysGrabObjectImpactDetector` to skip impact damage calculations when the valuable's `RoomVolumeCheck` reports it as being inside a safe zone. The HUD indicator is drawn using InfiniCore's canvas-based HUD system and updates each frame based on the player's current zone status.

## Compatibility

- **Client-side** -- Each player's protection runs locally; no host requirement
- No network traffic; all checks use local zone detection
- Compatible with R.E.P.O. 0.4.0+

## Requirements

- [InfiniCore](https://thunderstore.io/c/repo/p/NAinfini/InfiniCore/)
