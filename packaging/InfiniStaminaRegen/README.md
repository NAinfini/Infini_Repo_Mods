# InfiniStaminaRegen

Passive stamina regeneration with sprint delay and ramp-up for R.E.P.O.

## Overview

InfiniStaminaRegen lets your stamina recover on its own after you stop sprinting. A configurable delay prevents regen from kicking in mid-sprint, and a ramp-up system gradually increases the regeneration speed over time so you recover faster the longer you rest. It keeps exploration fluid without removing the cost of sprinting.

## Features

- Smooth per-frame stamina regeneration
- Configurable delay after sprinting before regen begins
- Ramp-up system that accelerates regen speed over time, from 1x up to a configurable max multiplier
- Runs only for the local player -- no network authority issues
- Active in level, arena, and shop scenes

## Configuration

| Setting | Default | Range | Description |
|---------|---------|-------|-------------|
| `Enabled` | `true` | -- | Master toggle for the mod |
| `RegenPerSecond` | `10` | 0 - 100 | Base stamina restored per second |
| `DelayAfterSprint` | `1` | 0 - 60 | Seconds to wait after sprinting before regen begins |
| `RampMaxMultiplier` | `1.5` | 1 - 5 | Maximum regen speed multiplier after ramp completes |
| `RampSeconds` | `3` | 0 - 30 | Time in seconds to ramp from 1x to max regen speed |

## How It Works

InfiniStaminaRegen patches `PlayerController.Start` to attach a MonoBehaviour that runs a regeneration tick every frame for the local player. When the player stops sprinting, a delay timer counts down for `DelayAfterSprint` seconds. Once the delay expires, stamina begins regenerating at `RegenPerSecond`. The regen rate starts at 1x and linearly ramps to `RampMaxMultiplier` over `RampSeconds`, rewarding longer rest periods with faster recovery. Sprinting at any point resets both the delay and the ramp progress.

## Compatibility

- **Client-side** -- runs only on the local player
- No network impact; stamina is applied locally
- Compatible with R.E.P.O. 0.4.0+

## Requirements

- [InfiniCore](https://thunderstore.io/c/repo/p/NAinfini/InfiniCore/)
