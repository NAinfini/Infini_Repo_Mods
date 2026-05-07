# Stamina Regen

## Goal

Add configurable stamina regeneration behavior that works cleanly with vanilla and modded stamina upgrades.

## Features

- Configurable stamina regen rate
- Optional delay after sprinting
- Upgrade-aware stamina multiplier
- Anti-stacking with vanilla or modded upgrades
- Host-authoritative config
- Toggleable per lobby or profile

## Core Dependencies

- Player registry
- Upgrade state tracker
- Host config sync
- Suite logger

## Design Rules

- Prefer modifying stamina behavior through targeted hooks.
- Avoid every-frame recalculation unless the game requires it.
- Do not override upgrade effects silently.
- Log detected upgrade interactions in debug mode.
