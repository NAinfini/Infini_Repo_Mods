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

## Implemented Slice

- Core policy resolves configured player cap with a hard limit.
- Compatibility message explicitly says everyone should install the same lobby-size mod.
- `InfiniMorePlayers` patches `GameManager.Awake`, `GameManager.SetMaxPlayers`, and `NetworkConnect.CreateLobby` to apply the configured cap to verified R.E.P.O. 0.4 lobby fields.
- `InfiniMorePlayers` patches `MenuPageLobby.Update` to publish the resolved lobby count beside the room name and log the active count/cap for diagnostics.
- Full late-join behavior lives in `InfiniLateJoin` rather than this package.
