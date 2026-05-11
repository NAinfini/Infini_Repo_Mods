# Flashlight QoL

Multiplies flashlight intensity and range when turned on.

## Configuration

| Key | Description |
|-----|-------------|
| `Enabled` | Toggle the mod on/off |
| `IntensityMultiplier` | Multiplier applied to flashlight intensity |
| `RangeMultiplier` | Multiplier applied to flashlight range |

## Behavior

- Harmony patches `FlashlightController.LightOn` to apply multipliers.
- Local-only; no multiplayer sync or battery behavior changes.
