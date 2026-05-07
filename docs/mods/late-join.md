# Late Join

## Goal

Allow players to join safely while a level is already in progress.

## Target Features

- Join while level is in progress
- Safe spawn handling for late joiners
- Current level state sync
- Player health and stamina state sync
- Extraction and truck state sync where possible
- Active config sync
- Duplicate spawn and duplicate inventory prevention

## Core Dependencies

- Player registry
- Network sync helpers
- Host config sync
- Suite logger

## Design Rules

- Host state is authoritative.
- Late joiners should receive state once, then transition to normal sync.
- Missing state must be logged clearly.
- Do not guess inventory, upgrade, or level state.

## Implemented Slice

- `InfiniLateJoin` is buildable as an individual package.
- Runtime patching is intentionally disabled and logs a warning until host-authoritative level, spawn, inventory, and upgrade sync paths are verified.
