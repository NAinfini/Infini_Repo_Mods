# Extraction Control

## Goal

Prevent accidental extraction and give the host/team clear extraction readiness information before leaving a level.

## Features

- Confirm extraction before activation
- Spawn a physical confirm button at each extraction point
- Require the confirm button before extraction activation
- Prevent accidental extraction while loot is still being loaded
- Warn if valuables are still in the cart or extraction zone
- Warn if remaining known map value is detectable
- Minimal configurable confirmation behavior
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
- `RequireConfirmButton`: requires the spawned confirm button before extraction activation.
- `ConfirmationWindowSeconds`: controls how long confirmation remains valid after pressing the spawned button.

Current hook targets:

- `ExtractionPoint.Start()`: creates a fixed runtime confirm button object.
- `ExtractionPoint.OnClick()`: blocks activation until the button was confirmed inside the window.

The confirm button uses fixed placement/size/text behavior in code; there are no scale, text, or offset configs.
