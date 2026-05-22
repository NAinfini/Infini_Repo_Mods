# InfiniSharedTeamUpgrades

When one player buys an upgrade, the whole team gets it.

## Overview

InfiniSharedTeamUpgrades removes the grind of individual upgrade purchases in R.E.P.O. When any player buys an upgrade, every teammate receives the same upgrade automatically. Late joiners are synced to the team's highest upgrade levels so nobody falls behind, no matter when they connect.

**Host-only** -- only the host needs this mod installed. Teammates play completely vanilla.

## Features

- **True Host-Only** -- Only the host needs the mod. Clients require zero installation; upgrades are distributed via the game's built-in RPCs
- **Auto-Discovery** -- All upgrade types (vanilla and modded) are detected automatically at runtime by scanning `StatsManager` dictionaries. No hardcoded upgrade list; won't break when R.E.P.O. ships new upgrades
- **Team-Wide Upgrades** -- Every upgrade purchase is distributed to all connected players instantly
- **Late Joiner Sync** -- Players who join mid-run are automatically brought up to the team's current upgrade levels
- **Share Notifications** -- Recipients see a brief HUD notification when they receive a shared upgrade (configurable)
- **Duplicate Prevention** -- Upgrade state is diffed before/after purchase to ensure the same upgrade is never applied twice

## Configuration

| Setting | Default | Description |
|---------|---------|-------------|
| `Enabled` | `true` | Master toggle for the mod |
| `ShowShareNotification` | `true` | Show a brief HUD notification when receiving a shared upgrade |

## How It Works

The mod hooks into the game's upgrade purchase flow via a Harmony patch on `ItemUpgrade.PlayerUpgrade`. The host detects the change by diffing `StatsManager` upgrade dictionaries before and after the purchase. For each new upgrade level, the host calls `PunManager.TesterUpgradeCommandRPC` for every other player to apply the same upgrade. When a new player joins, the host compares their upgrade levels against the team maximum and distributes any missing upgrades.

Because the host's Harmony patch fires for all players' purchases (the game syncs upgrades via Photon RPCs natively), no client-side mod installation is needed.

## Compatibility

- **Host-only** -- Only the host needs the mod installed
- Auto-discovers all `playerUpgrade*` keys, including modded upgrades from other mods
- Compatible with R.E.P.O. 0.4.0+

## Requirements

- [InfiniCore](https://thunderstore.io/c/repo/p/NAinfini/InfiniCore/)
