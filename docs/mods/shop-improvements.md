# Shop Improvements

## Goal

Improve shop readability, configuration, and multiplayer state consistency.

## Features

- Better shop item visibility
- Configurable shop stock
- Optional more shop items
- Shop purchase history
- Late-join shop purchase sync
- Optional Team Status HUD shop summary

## Core Dependencies

- Network sync helpers
- Host config sync
- Suite logger
- Late-join state sync

## Design Rules

- Host shop state is authoritative.
- Do not duplicate purchases for late joiners.
- Configurable stock changes must be explicit.
- Log shop sync failures clearly.

## Implemented Slice

- Core policy for explicit stock overrides and upgrade price multiplier.
- Purchase history tracker counts shopping-list additions/removals by item name.
- Purchase history can emit sorted diagnostic summaries such as `Health Pack:2, Upgrade B:1`.
- Configurable `ItemStockOverride`, `UpgradeStockOverride`, and `HealthPackStockOverride` apply before `ShopManager.ShopInitialize()`.
- Configurable `UpgradePriceMultiplier` applies after `ShopManager.UpgradeValueGet()`.
- Purchase history currently records locally for diagnostics groundwork; network sync is not implemented yet.
