# Revive Head

Revive dead players by bringing their death head to the truck or extraction point.

## Configuration

| Key | Description |
|-----|-------------|
| `Enabled` | Toggle the mod on/off |
| `ReviveInTruck` | Allow revival when head reaches the truck |
| `ReviveInExtraction` | Allow revival when head reaches an extraction point |

## Behavior

- Uses `ConditionalWeakTable` for per-head state tracking.
- Draws a HUD marker showing revival progress.
- No revive cost, revive limits, or late-joiner handling.
