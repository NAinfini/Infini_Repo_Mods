# InfiniMorePlayers

Raise the lobby player cap beyond the default 4.

## Overview

R.E.P.O. ships with a 4-player lobby limit. InfiniMorePlayers lets the host increase that cap up to 16, so larger friend groups can play together without leaving anyone behind. The mod handles the game's internal limit, Photon room settings, and Steam lobby size all in one place.

## Features

- Configurable maximum player count up to 16
- Updates GameManager, Photon room capacity, and Steam lobby size simultaneously
- Host-only -- clients join normally without needing the mod installed
- Works with both new and existing lobbies

## Configuration

| Setting | Default | Range | Description |
|---------|---------|-------|-------------|
| `Enabled` | `true` | -- | Master toggle for the mod |
| `MaxPlayers` | `6` | 1 - 16 | Maximum number of players allowed in the lobby |

## How It Works

InfiniMorePlayers sets `GameManager.maxPlayers` to your configured value and ensures the Photon room and Steam lobby are created with a matching player cap. Because lobby capacity is determined at creation time by the host, only the host's configuration matters. Clients connect through normal matchmaking and are subject to whatever cap the host has set.

## Compatibility

- **Host-only** -- only the host needs this mod installed
- Clients join without any mod requirement; the host's config controls the cap
- Compatible with R.E.P.O. 0.4.0+

## Requirements

- [InfiniCore](https://thunderstore.io/c/repo/p/NAinfini/InfiniCore/)
