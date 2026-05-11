# InfiniEnemyOrbs

More enemy orb drops for bigger lobbies.

## Overview

R.E.P.O. caps enemy orb drops at 3 by default, which feels stingy once you have more than a few players fighting over loot. InfiniEnemyOrbs raises that cap to a configurable value so everyone gets a fair share of the spoils.

## Features

- Increases the maximum number of orbs an enemy can drop (game default is 3)
- Fully configurable cap up to 100 orbs per enemy
- Works with all enemy types
- Host-only -- seamless for clients, no install needed on their end

## Configuration

| Setting | Default | Range | Description |
|---------|---------|-------|-------------|
| `Enabled` | `true` | -- | Master toggle for the mod |
| `MaxOrbs` | `10` | 1 - 100 | Maximum orbs a single enemy can drop |

## How It Works

InfiniEnemyOrbs patches `EnemyHealth.Awake` to override the `spawnValuableMax` field on each enemy when they spawn. The new value is clamped to your configured `MaxOrbs`. Because orb drops are determined server-side, only the host's configuration matters.

## Compatibility

- **Host-only** -- only the host needs this mod installed
- Orb drops are server-authoritative; clients receive the results automatically
- Compatible with R.E.P.O. 0.4.0+

## Requirements

- [InfiniCore](https://thunderstore.io/c/repo/p/NAinfini/InfiniCore/)
