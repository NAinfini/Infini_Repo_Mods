# Safe Zone Protection

## Goal

Prevent unwanted damage in truck, shop, or extraction safe zones when configured.

## Features

- Prevent player damage in safe zones
- Prevent valuable damage in safe zones
- Optional physics protection
- Configurable zones and toggles
- Clear rule that protection only applies inside a valid safe zone

## Core Dependencies

- Player registry
- Valuable tracker
- Zone detection helpers
- Host config sync
- Suite logger

## Design Rules

- Protection must be zone-scoped.
- Normal damage behavior returns outside safe zones.
- Do not suppress damage silently; log protected events in debug mode.
- Keep physics protection separate from health/value protection.

## Implemented Slice

- `Enabled`: toggles player damage protection.
- `ProtectTruck`: blocks `PlayerHealth.Hurt` and `PlayerHealth.HurtOther` while the player is in the truck.
- `ProtectExtraction`: blocks `PlayerHealth.Hurt` and `PlayerHealth.HurtOther` while the player is in the extraction zone.

Current hook targets: `PlayerHealth.Hurt()` and `PlayerHealth.HurtOther()` in R.E.P.O. 0.4.
