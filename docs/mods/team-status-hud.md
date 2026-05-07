# Team Status HUD

## Goal

Show compact, useful team status information that helps players answer: what is happening, what still matters, and are we safe to leave?

## Features

- Team value extracted
- Value currently in cart
- Value in truck or extraction zone
- Known remaining map value
- Value lost this level
- Quota or target progress, if exposed
- Time spent in level
- Extraction readiness
- Cart location or distance
- Cart value
- Cart item count
- Cart damage protection status
- Player health
- Player stamina
- Player death or downed state
- Dead-player head location or status
- Player upgrade summary
- Extraction zone status
- Truck status
- Shop or safe-zone status
- Remaining useful valuables, if detectable
- Recent enemy ping
- Nearby known enemies, if detectable
- Recent player damage
- Recent pings
- Ping owner
- Ping distance
- Config sync state, debug only
- Upgrade sync state, debug only
- Player state sync state, debug only
- Failed hooks, debug only
- Network sync failures, debug only
- Conflicting mods, debug only
- Expensive fallback warnings, debug only

## Display Modes

- Off
- Compact
- Expanded hold-key
- Spectator only
- Host/debug only

## Core Dependencies

- Valuable tracker
- Cart tracker
- Player registry
- Ping target detector
- Zone detector
- Upgrade state tracker
- Network sync helpers
- Suite logger

## Design Rules

- No clutter by default.
- Do not show uncertain values as exact facts.
- Remaining map value must be marked as known remaining, not guaranteed total.
- Expensive scans must be event-driven or rate-limited.
- HUD entries should support decisions, not just display raw stats.

## Implemented Slice

- `InfiniTeamStatusHud` is buildable as an individual package.
- `InfiniTeamStatusHud` renders a compact `OnGUI` overlay using verified local state: health, stamina, level count, cart item count/value, and extraction haul progress when known.
- Expanded details are shown while holding the configured key.
- Unknown values are shown as `?`; it does not guess remaining map value or hidden enemy state.
