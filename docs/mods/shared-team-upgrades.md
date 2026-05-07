# Shared Team Upgrades

## Goal

Share team upgrades consistently and sync upgrade state for late joiners.

## Features

- Shared upgrades across the team
- Late-join upgrade sync
- Run recovery for upgrade and team state
- Event-driven sync on upgrade purchase or use
- Sync on player join
- Sync on level load
- Modded upgrade support
- Per-upgrade toggles
- Optional chance-based sharing
- Duplicate-prevention logic
- Health upgrade behavior applied consistently
- Upgrade audit/debug view

## Core Dependencies

- Upgrade state tracker
- Player registry
- Network sync helpers
- Host config sync
- Suite logger

## Design Rules

- Do not check upgrades every frame.
- Send upgrade sync only when state changes, a player joins, or a level loads.
- Prevent duplicate upgrade application.
- Log mismatched player upgrade state in debug mode.

## Implemented Slice

- Core team upgrade state tracker records upgrade levels by upgrade key.
- Duplicate purchase/application events are ignored by event id.
- Host snapshots merge by highest known level to support run recovery and late-join sync.
- Snapshot serialization is deterministic for network sync.
- Clients merge an existing host snapshot from Photon room properties at startup when available.
- Logs include compact upgrade summaries such as `health:1, energy:2`.
- First live hooks record `ItemUpgradePlayerHealth`, `ItemUpgradePlayerEnergy`, `ItemUpgradePlayerSprintSpeed`, `ItemUpgradePlayerGrabStrength`, `ItemUpgradePlayerGrabRange`, and `ItemUpgradePlayerExtraJump` upgrade events.
- Hosts publish the recorded team upgrade snapshot to Photon room properties.
- Shared application of upgrade effects to other players is not implemented yet; each effect path must be verified before applying extra upgrades.
