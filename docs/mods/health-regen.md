# Health Regen

Local-only passive health regeneration for the local player.

## Configuration

| Key | Description |
|-----|-------------|
| `Enabled` | Toggle the mod on/off |
| `HealPerSecond` | Amount of health restored per second |
| `DelayAfterDamage` | Seconds to wait after taking damage before regen resumes |

## Behavior

- Detects damage by monitoring health decreases each frame.
- After a damage event, waits `DelayAfterDamage` seconds before resuming regen.
- Heals the local player only; no network sync or host authority.
- Does not interact with upgrades or other healing sources.
