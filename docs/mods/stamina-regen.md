# Stamina Regen

Local-only stamina regeneration with configurable ramp.

## Configuration

| Key | Description |
|-----|-------------|
| `Enabled` | Toggle the mod on/off |
| `RegenPerSecond` | Stamina restored per second |
| `DelayAfterSprint` | Seconds to wait after sprinting before regen resumes |

## Behavior

- Only active in level, arena, and shop scenes.
- Waits `DelayAfterSprint` seconds after sprinting stops before regenerating.
- Local-only; no host-authoritative config or network sync.
- Does not interact with stamina upgrades.
