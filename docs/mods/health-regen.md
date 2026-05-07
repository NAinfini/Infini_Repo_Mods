# Health Regen

## Goal

Add configurable passive health regeneration without stacking incorrectly with upgrades or other suite modules.

## Features

- Configurable health regen amount
- Configurable regen interval
- Optional delay after taking damage
- Configurable max health cap
- Upgrade-aware behavior
- Anti-stacking rules
- Host/client sync rules

## Core Dependencies

- Player registry
- Host config sync
- Suite logger

## Design Rules

- Regeneration should be timer-based, not frame-based.
- Do not heal dead players unless explicitly configured.
- Do not exceed the configured health cap.
- Log when regen is disabled due to config or missing player state.
