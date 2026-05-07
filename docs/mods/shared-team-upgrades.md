# Shared Team Upgrades

## Goal

Share team upgrades consistently and sync upgrade state for late joiners.

## Features

- Shared upgrades across the team
- Late-join upgrade sync
- Run recovery for upgrade and team state
- Event-driven sync on upgrade purchase or use
- Sync on player join
- Sync on level load
- Modded upgrade support
- Per-upgrade toggles
- Optional chance-based sharing
- Duplicate-prevention logic
- Health upgrade behavior applied consistently
- Upgrade audit/debug view

## Core Dependencies

- Upgrade state tracker
- Player registry
- Network sync helpers
- Host config sync
- Suite logger

## Design Rules

- Do not check upgrades every frame.
- Send upgrade sync only when state changes, a player joins, or a level loads.
- Prevent duplicate upgrade application.
- Log mismatched player upgrade state in debug mode.
