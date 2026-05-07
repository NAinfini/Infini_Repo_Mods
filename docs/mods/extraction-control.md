# Extraction Control

## Goal

Prevent accidental extraction and give the host/team clear extraction readiness information before leaving a level.

## Features

- Confirm extraction before activation
- Require a second extraction button press within a configurable confirmation window
- Prevent accidental extraction while loot is still being loaded
- Warn if valuables are still in the cart or extraction zone
- Warn if remaining known map value is detectable
- Configurable confirmation behavior
- Host-authoritative extraction decision
- Optional compact status for Team Status HUD

## Core Dependencies

- Valuable tracker
- Cart tracker
- Zone detector
- Network sync helpers
- Host config sync
- Suite logger

## Design Rules

- Do not block extraction permanently if detection fails.
- Detection failures must be logged and shown clearly during development.
- Remaining map value must be treated as known-only unless the game exposes a reliable total.
- Host decision is authoritative in multiplayer.

## Implemented Slice

- `Enabled`: toggles the module.
- `RequireSecondPress`: blocks the first extraction click and allows a confirming click.
- `ConfirmationWindowSeconds`: controls how long the confirming click remains valid.

Current hook target: `ExtractionPoint.OnClick()` in R.E.P.O. 0.4.
