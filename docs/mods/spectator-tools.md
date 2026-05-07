# Spectator Tools

## Goal

Improve spectator information and camera usability after a player dies.

## Features

- Better player cycling
- Better camera controls
- Show player health and status
- Show pings while spectating
- Show extraction and cart state
- Optional map or info view if available

## Core Dependencies

- Player registry
- Ping system
- Cart tracker
- Suite logger

## Design Rules

- Spectator tools should not affect live player state.
- Keep UI readable and optional.
- Do not expose hidden information unless explicitly configured.
- Log spectator target failures in debug mode.

## Implemented Slice

- Core spectator target cycler supports next/previous target wrapping.
- `InfiniSpectatorTools` patches the verified `SpectateNameUI.SetName` path to add a compact dead-player marker to the existing spectator name UI.
- `InfiniSpectatorTools` also applies configurable spectator camera distance and near-clip settings through verified `SpectateCamera` fields.
- Target selection rewrites are not implemented because the existing camera state machine owns player switching.
