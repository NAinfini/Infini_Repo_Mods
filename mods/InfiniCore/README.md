# InfiniCore

Shared core library powering every Infini mod for R.E.P.O.

## Overview

InfiniCore is the foundation that all Infini mods depend on. It provides common utilities for logging, HUD rendering, runtime callbacks, and version-safe reflection so that each mod stays lightweight and consistent. **This mod does nothing on its own** -- install it as a dependency when using any Infini mod.

## Features

- **InfiniLog** -- Structured logging with per-mod prefixes for clean BepInEx console output
- **InfiniHud** -- Canvas-based HUD system using R.E.P.O.'s native UI style (no IMGUI)
- **InfiniRuntimeHost** -- Per-frame update callbacks without requiring a MonoBehaviour in every mod
- **SafeAccessTools** -- Version-safe reflection helpers that prevent crashes when game internals change between updates

## Configuration

No configuration required. InfiniCore has no config entries.

## How It Works

InfiniCore registers itself as a BepInEx plugin (`nainf.infini.core`) and initializes its subsystems on startup. Other Infini mods reference it as a dependency to access shared utilities rather than duplicating common code. The HUD system hooks into the game's existing Canvas pipeline, and the runtime host provides a centralized `Update` loop that mods can subscribe to.

## Compatibility

- **Standalone** -- This is a library, not a gameplay mod
- No network impact; utilities run locally
- Compatible with R.E.P.O. 0.4.0+

## Requirements

- [BepInEx 5](https://thunderstore.io/c/repo/p/BepInEx/BepInExPack/)
