# InfiniSharedTeamUpgrades

When one player buys an upgrade, the whole team gets it.

## Overview

InfiniSharedTeamUpgrades removes the grind of individual upgrade purchases in R.E.P.O. When any player buys an upgrade, every teammate receives the same upgrade automatically. Late joiners are synced to the team's highest upgrade levels so nobody falls behind, no matter when they connect.

## Features

- **Team-Wide Upgrades** -- Every upgrade purchase is distributed to all connected players instantly
- **13 Supported Upgrades** -- Health, Stamina, Speed, Strength, Range, Throw, Launch, Extra Jump, Map Player Count, Tumble Climb, Tumble Wings, Crouch Rest, Death Head Battery
- **Late Joiner Sync** -- Players who join mid-run are automatically brought up to the team's current upgrade levels
- **Host-Only Distribution** -- The master client handles all upgrade distribution to prevent duplicates and conflicts
- **Duplicate Prevention** -- Upgrade events are tracked by ID so the same upgrade is never applied twice

## Configuration

| Setting | Default | Range | Description |
|---------|---------|-------|-------------|
| `Enabled` | `true` | -- | Master toggle for the mod |
| `ShareVanillaUpgrades` | `true` | -- | Distribute purchased upgrades to all teammates |

## How It Works

The mod hooks into the game's upgrade purchase flow. When a player buys an upgrade, the host detects the change by diffing the `StatsManager` upgrade dictionaries before and after the purchase. For each new upgrade level, the host calls `PunManager.TesterUpgradeCommandRPC` for every other player to apply the same upgrade. Upgrade state is tracked per player and per upgrade type to determine what each teammate is missing. When a new player joins, the host compares their upgrade levels against the team maximum and distributes any missing upgrades. Duplicate applications are ignored by tracking processed event IDs.

## Compatibility

- **Host-only** -- Only the host needs the mod; upgrades are distributed via the game's existing `TesterUpgradeCommandRPC`
- No custom networking; uses built-in RPC calls
- Compatible with R.E.P.O. 0.4.0+

## Requirements

- [InfiniCore](https://thunderstore.io/c/repo/p/NAinfini/InfiniCore/)
