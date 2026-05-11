# Shared Team Upgrades

Shares purchased upgrades across all team members with late-joiner sync.

## Configuration

| Key | Description |
|-----|-------------|
| `Enabled` | Toggle the mod on/off |
| `ShareVanillaUpgrades` | Share vanilla upgrade purchases to teammates |
| `SyncLateJoinerUpgrades` | Sync the team's upgrade state to players who join late |

## Behavior

- Tracks upgrade levels via `StatsManager` upgrade dictionaries.
- Hooks verified vanilla upgrade events: `ItemUpgradePlayerHealth`, `ItemUpgradePlayerEnergy`, `ItemUpgradePlayerSprintSpeed`, `ItemUpgradePlayerGrabStrength`, `ItemUpgradePlayerGrabRange`, `ItemUpgradePlayerExtraJump`.
- Hosts diff verified `playerUpgrade*` dictionaries around `ItemUpgrade.PlayerUpgrade` and apply missing teammate levels through `PunManager.TesterUpgradeCommandRPC`.
- Hosts publish team upgrade snapshots to Photon room properties.
- Hosts sync late joiners to the team's highest verified vanilla upgrade levels after the joining player's SteamID is available.
- Duplicate purchase/application events are ignored by event ID.
- Host snapshots merge by highest known level for run recovery.

## Not Included

No per-upgrade toggles, chance-based sharing, modded upgrade support, or debug view.
