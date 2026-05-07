# Death Chat

## Goal

Document and preserve R.E.P.O. 0.4's verified disabled-player text chat behavior.

## Features

- Dead players can use the game's existing text chat behavior.
- The plugin logs the verified text-chat behavior at startup.
- No voice routing changes are installed.

## Core Dependencies

- Suite logger

## Design Rules

- Do not patch Photon Voice routing.
- Do not add hidden enemy or loot information.
- Treat existing text chat support as complete unless the game removes it.

## Implemented Slice

- `InfiniDeathChat` is buildable as an individual package.
- R.E.P.O. 0.4 already routes text chat for disabled players through `ChatManager`; the plugin logs that state.
- Dead-player voice routing is intentionally out of scope.
