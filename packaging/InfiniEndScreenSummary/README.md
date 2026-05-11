# InfiniEndScreenSummary

Detailed per-player stats overlay at the end of every level in R.E.P.O.

## Overview

InfiniEndScreenSummary tracks what happened during each level and displays a stats overlay when the level ends. It covers combat performance, extraction value with per-player attribution, and losses -- giving your team a clear picture of who did what. The overlay persists across scene changes and can be reopened anytime with a keybind.

## Features

- Tracks enemy kills and enemy damage dealt per player
- Tracks damage taken and deaths per player
- Per-player value extracted, attributed using the game's grabber contribution weights
- Tracks total value lost and destroyed during the level
- Standalone persistent Canvas that survives scene transitions
- Auto-hide timer or manual dismiss with ESC
- Reopen the last summary anytime with a configurable key

## Configuration

| Setting | Default | Range | Description |
|---------|---------|-------|-------------|
| `Enabled` | `true` | -- | Track stats during levels |
| `ShowModal` | `true` | -- | Show the stats overlay at level end |
| `ModalAutoHideSeconds` | `0` | 0 - 120 | Seconds before auto-hiding the overlay (0 = manual close only) |
| `ReopenKey` | `F8` | -- | Key to reopen the last summary |

## How It Works

InfiniEndScreenSummary hooks into verified R.E.P.O. 0.4 events for enemy damage, enemy kills, player damage taken, player deaths, and value loss. Valuable extraction is recorded from `ValuableObject.AddToDollarHaulList` and allocated across players using the game's stored grabber contribution time dictionaries -- the player who carried an item longer gets proportionally more credit. When `RunManager.ChangeLevel` completes or fails a level, the summary is rendered on a standalone Canvas that is independent of the game's UI hierarchy, so it survives scene transitions. Press ESC or the reopen key to dismiss or bring the overlay back.

## Compatibility

- **Client-side** -- all stat tracking and display runs locally
- No network impact; stats are gathered from local game events
- Compatible with R.E.P.O. 0.4.0+

## Requirements

- [InfiniCore](https://thunderstore.io/c/repo/p/NAinfini/InfiniCore/)
