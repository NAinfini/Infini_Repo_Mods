# More Players

## Goal

Support larger lobbies while keeping lobby state, UI, and join behavior understandable.

## Features

- Configurable lobby/player cap
- Lobby UI player count fixes
- Join failure diagnostics
- Compatibility warning for other lobby-size mods
- Clear "everyone needs this mod" requirement

## Core Dependencies

- Player registry
- Suite logger
- Compatibility checker
- Host config sync

## Design Rules

- Be explicit when host-only behavior is not possible.
- Warn if another lobby-size mod is installed.
- Log join failures with actionable context.
- Do not hide lobby errors behind silent retries.
