# Team Economy HUD

## Goal

Show useful team economy information without cluttering the screen.

## Features

- Team value extracted
- Value currently in cart
- Remaining value on map if detectable
- Value lost
- Quota or target progress if exposed
- Optional compact HUD mode
- Optional host-only or debug mode

## Core Dependencies

- Valuable tracker
- Cart tracker
- Network sync helpers
- Suite logger

## Design Rules

- Do not show unreliable values as facts.
- Prefer compact display by default.
- Expensive remaining-value scans must be avoided or rate-limited.
- Mark unsupported values clearly during development.
