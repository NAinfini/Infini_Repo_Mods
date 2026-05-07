# Ping System

## Goal

Add a lightweight, networked ping system for communication and object marking.

## Target Features

- Ping ground
- Ping item or valuable
- Ping door
- Ping enemy
- Ping cart
- Ping extraction
- Ping danger
- Ping "come here"
- Quick ping
- Radial ping wheel
- Smart target detection
- Object-following pings
- Native-looking highlight mode
- Distance display
- Configurable keybind
- Configurable range, cooldown, and duration
- Lightweight network events only

## Core Dependencies

- Ping target detector
- Player registry
- Network sync helpers
- Suite logger

## Design Rules

- Network only ping create, update, and remove events.
- Object-following pings must stop cleanly when the object despawns.
- Door pings should show door state if detectable.
- Cooldowns should prevent network spam.

## Implemented Slice

- Core ping policy handles enabled state, cooldown, duration, and range.
- Core ping visuals clamp configured amount, frequency, and duration to explicit safety caps.
- `InfiniPingSystem` patches the game's verified built-in `ItemEquippable.SendPing` path to make item pings more visible/configurable.
- `InfiniPingSystem` exposes `MaxItemPingAmount`, `MaxItemPingFrequency`, and `MaxItemPingDuration` safety caps.
- `InfiniPingSystem` adds networked world pings using a camera raycast, Photon RaiseEvent messages, cooldowns, duration, range, and simple on-screen labels.
- World ping types include go, danger, item, door, enemy, cart, and extraction markers.
- Holding the ping key opens an IMGUI radial wheel after a configurable delay; releasing sends the selected ping type.
- Object-following custom ping labels are implemented for Photon-backed raycast targets; if the object despawns, the marker falls back to the original hit position until it expires.
