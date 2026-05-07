# REPO Suite Core

## Goal

REPO Suite Core is the shared library for the mod suite. It should provide common systems that every mod can use instead of each mod implementing its own hooks, config, logging, network sync, and cache logic.

## Responsibilities

- Shared config system
- Host-authoritative config sync
- Central suite logger
- Player registry and cached player lookups
- Network sync helpers
- Hook registry to avoid duplicate Harmony patches
- Cart tracker
- Valuable tracker
- Upgrade state tracker
- Ping target detector
- Zone detector
- Compatibility checker
- Performance guard
- Debug and compatibility overlay
- Failed-hook warnings
- Known conflicting mod warnings

## Suite Logger

The logger should be used by every mod.

Required behavior:

- Log levels: error, warning, info, debug, trace
- Per-module tags such as `[Core]`, `[ShrinkCart]`, `[EndScreen]`, `[Ping]`, and `[Upgrades]`
- Configurable debug and trace logging
- Host/client/network event logging
- Failed-hook logging
- Compatibility warning logging
- Performance warning logging
- Optional in-game debug log viewer
- Copyable debug report for user support

The copied debug report should include:

- Suite version
- Enabled modules
- Game version, if detectable
- BepInEx version, if detectable
- Installed related or conflicting mods, if detectable
- Config summary
- Recent errors and warnings
- Recent network sync failures
- Failed hooks

The logger must avoid every-frame spam by default and should redact private/user-specific paths where practical.

## Performance Rules

- Prefer game events and Harmony hooks over polling.
- Use timed low-frequency checks only when hooks are not available.
- Avoid repeated full-scene scans.
- Cache player, cart, valuable, and upgrade references carefully.
- Use dirty flags for state changes.
- Send network messages only when state changes.
- Fail visibly during development when required hooks cannot be found.
- Do not silently fake success paths.

## Release Strategy

Start with the core library inside the same repository as the mods. Publish it as a separate Thunderstore dependency only after multiple mods rely on it and the public API has stabilized.
