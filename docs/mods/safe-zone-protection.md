# Safe Zone Protection

Prevents damage in truck and extraction safe zones.

## Configuration

| Key | Description |
|-----|-------------|
| `Enabled` | Toggle the mod on/off |
| `ProtectTruck` | Block player damage while in the truck |
| `ProtectExtraction` | Block player damage while in the extraction zone |
| `ProtectValuables` | Protect valuables from impact damage in safe zones |

## Behavior

- Patches `PlayerHealth.Hurt` to cancel damage when the player is in the truck or extraction point.
- Optionally protects valuables from impact damage in safe zones.
- Protection only applies inside valid safe zones; normal damage resumes outside.
