# InfiniPingSystem

Networked world ping system with radial wheel, typed markers, and audio cues for R.E.P.O.

## Overview

InfiniPingSystem adds a full team communication layer to R.E.P.O. Hold middle mouse to open a radial wheel, pick a ping type, and drop a world marker that every player can see in real time. It also enhances the game's built-in item ping to make valuable highlights more visible and longer-lasting.

## Features

- **Radial Ping Wheel** -- Hold the ping key to open a 7-type radial selector: GO, DANGER, ITEM, DOOR, ENEMY, CART, EXTRACT
- **World Markers** -- Release to place a marker at the raycast hit point showing type icon, owner name, and live distance
- **Multiplayer Sync** -- Pings broadcast via Photon custom events (code 72) so all players see them instantly
- **Object Following** -- Pings placed on Photon-backed objects (enemies, valuables, carts) follow them as they move
- **Procedural Audio** -- Each ping type plays a distinct procedurally generated tone for audio clarity
- **Item Ping Enhancement** -- Boosts the game's native item ping visibility with configurable amount, frequency, and duration
- **Fade & Expire** -- Markers fade out smoothly over their configured duration

## Configuration

### World Ping

| Setting | Default | Range | Description |
|---------|---------|-------|-------------|
| `Enabled` | `true` | -- | Master toggle for the entire mod |
| `WorldPingEnabled` | `true` | -- | Enable the world ping marker system |
| `WorldPingKey` | `Mouse2` | -- | Key to open the radial wheel (middle mouse button) |
| `WorldPingRange` | `80` | 5 -- 500 | Maximum raycast distance for placing pings |
| `WorldPingCooldown` | `1` | 0 -- 30 | Seconds between pings |
| `WorldPingDuration` | `6` | 1 -- 60 | How long a ping marker stays visible |
| `FollowTargetedObjects` | `true` | -- | Pings follow the targeted object if it has a PhotonView |
| `FollowMarkerOffsetY` | `0.5` | 0 -- 5 | Vertical offset above a followed object |

### Radial Wheel

| Setting | Default | Range | Description |
|---------|---------|-------|-------------|
| `RadialWheelDelay` | `0.2` | 0 -- 2 | Seconds before the radial wheel appears on hold |
| `RadialWheelRadius` | `120` | 60 -- 300 | Pixel radius of the radial wheel |
| `RadialWheelDeadZone` | `30` | 0 -- 150 | Center dead zone radius; cursor must leave this to select |

### Item Ping Enhancement

| Setting | Default | Range | Description |
|---------|---------|-------|-------------|
| `ItemPingAmount` | `1.35` | 0 -- 10 | Item highlight intensity multiplier |
| `ItemPingFrequency` | `10` | 0 -- 25 | Item highlight pulse frequency |
| `ItemPingDuration` | `1.5` | 0 -- 15 | How long the item highlight lasts |
| `MaxItemPingAmount` | `10` | 0 -- 25 | Safety cap for ping amount |
| `MaxItemPingFrequency` | `25` | 0 -- 50 | Safety cap for ping frequency |
| `MaxItemPingDuration` | `15` | 0 -- 60 | Safety cap for ping duration |

### Audio

| Setting | Default | Range | Description |
|---------|---------|-------|-------------|
| `PingAudioEnabled` | `true` | -- | Play a sound when a ping is placed |
| `PingAudioVolume` | `0.35` | 0 -- 1 | Volume of ping audio cues |

## How It Works

When the player holds the configured ping key, a radial wheel overlay appears after a short delay. Moving the cursor toward a segment selects one of seven ping types. On release, a camera raycast determines the world hit point and, if applicable, identifies a Photon-networked object under the cursor. The ping data (position, type, owner, optional PhotonView ID) is broadcast to all players via `PhotonNetwork.RaiseEvent` with event code 72. Each client spawns a screen-space marker that shows the ping icon, the sender's name, and the distance from the local player, updating every frame. If the ping targets a networked object, the marker follows the object's transform. Markers fade out over their configured duration and are then cleaned up. Audio tones are generated procedurally per ping type using `AudioClip.Create` with computed waveform samples.

## Compatibility

- **Both (host + clients)** -- All players need the mod to see and send pings
- Pings are synchronized via Photon `RaiseEvent`; no RPCs or game state modifications
- Compatible with R.E.P.O. 0.4.0+

## Requirements

- [InfiniCore](https://thunderstore.io/c/repo/p/NAinfini/InfiniCore/)
