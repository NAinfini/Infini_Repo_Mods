# Ping System

World ping system via configurable key with radial wheel and multiplayer sync.

## Configuration

| Key | Description |
|-----|-------------|
| `Enabled` | Toggle the mod on/off |
| `WorldPingEnabled` | Enable world pings |
| `WorldPingKey` | Key to trigger world ping (default: middle mouse) |
| `RadialWheelDelay` | Delay before radial wheel opens on hold |
| `RadialWheelRadius` | Radial wheel display radius |
| `RadialWheelDeadZone` | Dead zone for radial wheel selection |
| `WorldPingRange` | Maximum raycast range for pings |
| `WorldPingCooldown` | Cooldown between pings |
| `WorldPingDuration` | How long pings remain visible |
| `FollowTargetedObjects` | Pings follow the targeted object if it moves |
| `FollowMarkerOffsetY` | Vertical offset for following markers |
| `ItemPingAmount` / `MaxItemPingAmount` | Item ping count and safety cap |
| `ItemPingFrequency` / `MaxItemPingFrequency` | Item ping rate and safety cap |
| `ItemPingDuration` / `MaxItemPingDuration` | Item ping duration and safety cap |

## Features

- Camera raycast to detect ping targets (go, danger, item, door, enemy, cart, extraction).
- IMGUI radial wheel for ping type selection (hold key, release to send).
- Multiplayer sync via Photon `RaiseEvent`.
- Object-following pings via Photon ViewID; falls back to hit position if object despawns.
- Configurable cooldown, duration, and range with safety caps.

## Not Included

No native game highlight mode.
