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
- Live spectator camera/UI patches are not implemented yet.
