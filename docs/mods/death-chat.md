# Death Chat

## Goal

Let dead players communicate when configured without giving excessive information by default.

## Features

- Dead players can chat if enabled
- Dead players can ping if enabled
- Spectators can see pings
- Optional limited dead-player ping types
- Optional integration with Spectator Tools

## Core Dependencies

- Player registry
- Ping system
- Network sync helpers
- Host config sync
- Suite logger

## Design Rules

- Disabled by default if it changes intended difficulty too much.
- Dead-player ping types should be configurable.
- Do not expose hidden enemy or loot information unless explicitly enabled.
- Log blocked dead-player communication in debug mode only.
