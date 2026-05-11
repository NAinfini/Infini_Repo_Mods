# Shop Improvements

Shop stock and price overrides with purchase history sync.

## Configuration

| Key | Description |
|-----|-------------|
| `Enabled` | Toggle the mod on/off |
| `ItemStockOverride` | Override stock count for shop items |
| `UpgradeStockOverride` | Override stock count for upgrades |
| `HealthPackStockOverride` | Override stock count for health packs |
| `UpgradePriceMultiplier` | Multiplier applied to upgrade prices |
| `SyncPurchaseHistory` | Sync purchase history via Photon events |
| `ShowShopSummary` | Show IMGUI shop summary overlay |

## Behavior

- Stock overrides apply before `ShopManager.ShopInitialize()`.
- Price multiplier applies after `ShopManager.UpgradeValueGet()`.
- Purchase history tracks shopping-list additions/removals by item name.
- Purchase history syncs compact sorted snapshots through Photon events and room properties.
- IMGUI overlay shows a shop summary when enabled.

## Not Included

No item visibility improvements, no late-join inventory sync.
