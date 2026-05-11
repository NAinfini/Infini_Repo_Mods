# InfiniFlashlightQol

Brighter, farther-reaching flashlights with configurable multipliers.

## Overview

The default flashlight in R.E.P.O. can feel underpowered in darker areas. InfiniFlashlightQol lets you boost both the brightness and range of your flashlight through simple multipliers, making exploration less of a squint-fest while keeping the atmosphere intact.

## Features

- Configurable intensity multiplier for flashlight brightness
- Configurable range multiplier for flashlight reach
- Stores original light values per flashlight for clean restoration when toggled
- Fully client-side -- each player controls their own flashlight settings

## Configuration

| Setting | Default | Range | Description |
|---------|---------|-------|-------------|
| `Enabled` | `true` | -- | Master toggle for the mod |
| `IntensityMultiplier` | `1.5` | 0.25 - 5.0 | Flashlight brightness multiplier |
| `RangeMultiplier` | `1.25` | 0.25 - 5.0 | Flashlight range multiplier |

## How It Works

InfiniFlashlightQol patches `FlashlightController.LightOn` to apply the configured multipliers each time a flashlight is turned on. The original intensity and range values are cached per flashlight instance, so the multipliers are always applied against the base values rather than compounding. Setting both multipliers to `1.0` effectively disables the mod without needing the toggle.

## Compatibility

- **Client-side** -- each player sees only their own flashlight changes
- No network impact; other players are unaffected
- Compatible with R.E.P.O. 0.4.0+

## Requirements

- [InfiniCore](https://thunderstore.io/c/repo/p/NAinfini/InfiniCore/)
