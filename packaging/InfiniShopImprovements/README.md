# InfiniShopImprovements

Configurable shop stock, upgrade pricing, and team purchase tracking for R.E.P.O.

## Overview

InfiniShopImprovements gives the host full control over how many items, upgrades, and health packs appear in the shop each round, plus a multiplier for upgrade prices. It also syncs every player's purchases across the lobby so a "Team Shopping" HUD panel can show what the squad picked up -- no more buying duplicate upgrades by accident.

## Features

- Override stock counts for general items, upgrades, and health packs independently
- Configurable upgrade price multiplier -- make upgrades cheaper for casual runs or pricier for a challenge
- Purchase history synced across all players via Photon events and room properties
- "Team Shopping" HUD panel displayed while in the shop, showing total picks and top purchased items
- Set any stock override to 0 to keep the game's default stock for that category

## Configuration

| Setting | Default | Range | Description |
|---------|---------|-------|-------------|
| `Enabled` | `true` | -- | Master toggle for the mod |
| `ItemStockOverride` | `0` | 0 - 99 | Override general item stock (0 = use game default) |
| `UpgradeStockOverride` | `0` | 0 - 99 | Override upgrade stock (0 = use game default) |
| `HealthPackStockOverride` | `0` | 0 - 99 | Override health pack stock (0 = use game default) |
| `UpgradePriceMultiplier` | `1.0` | 0 - 10 | Multiplier applied to upgrade prices |
| `SyncPurchaseHistory` | `true` | -- | Sync purchase tracking across players via Photon |
| `ShowShopSummary` | `true` | -- | Show team purchase HUD summary while in the shop |

## How It Works

Stock overrides are applied before `ShopManager.ShopInitialize()` runs, replacing the game's default counts with your configured values. The upgrade price multiplier hooks into `ShopManager.UpgradeValueGet()` to scale prices after the game calculates them. Purchase history is broadcast via Photon event code 73 and persisted in room properties so late joiners stay in sync. When `ShowShopSummary` is enabled, a native-style HUD panel appears during the shop phase listing total items purchased and the top picks across the team.

## Compatibility

- **Host-only** for stock overrides and pricing -- the host's ShopManager controls shop contents
- Purchase history sync requires all players to have the mod installed
- Compatible with R.E.P.O. 0.4.0+

## Requirements

- [InfiniCore](https://thunderstore.io/c/repo/p/NAinfini/InfiniCore/)
