# Shared Health Packs

## Goal

Make health packs help the team according to configurable sharing rules.

## Features

- Heal all players by pack amount
- Split healing evenly across the team
- Full team heal mode
- Optional range requirement
- Optional dead or downed-player behavior
- Duplicate-heal prevention
- Clear host/client ownership

## Core Dependencies

- Player registry
- Network sync helpers
- Host config sync
- Suite logger

## Design Rules

- Healing should be applied once by the authoritative side.
- Client visuals should not create duplicate healing.
- Dead-player behavior must be explicit in config.
- Log shared-heal events in debug mode.
