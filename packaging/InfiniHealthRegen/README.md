# InfiniHealthRegen

Passive health regeneration with a configurable damage delay.

## Overview

InfiniHealthRegen adds slow, passive health recovery to R.E.P.O. After a configurable cooldown following damage, your health gradually ticks back up. It keeps runs forgiving without removing the tension of taking hits, since regen pauses the moment you get hurt.

## Features

- Smooth passive health regeneration over time
- Configurable heal rate and post-damage cooldown
- Fractional accumulation -- sub-integer healing is tracked precisely so nothing is lost
- Runs only for the local player, avoiding any network authority issues

## Configuration

| Setting | Default | Range | Description |
|---------|---------|-------|-------------|
| `Enabled` | `true` | -- | Master toggle for the mod |
| `HealPerSecond` | `1` | 0 - 100 | Health points restored per second |
| `DelayAfterDamage` | `5` | 0 - 60 | Seconds to wait after taking damage before regen resumes |

## How It Works

InfiniHealthRegen patches `PlayerHealth.Update` to run a regeneration tick each frame for the local player. It compares the player's current health against the previous frame to detect damage; when damage is detected, a cooldown timer starts. Once the cooldown expires, health accumulates fractionally each frame (since health is stored as an integer, sub-point amounts are banked until they reach a whole number). Setting `HealPerSecond` to `0` effectively disables regeneration.

## Compatibility

- **Client-side** -- runs only on the local player
- No network impact; healing is applied locally
- Compatible with R.E.P.O. 0.4.0+

## Requirements

- [InfiniCore](https://thunderstore.io/c/repo/p/NAinfini/InfiniCore/)
