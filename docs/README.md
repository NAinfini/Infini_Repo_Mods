# REPO Mod Suite Docs

This directory tracks the shared library and mod ideas for the R.E.P.O. mod suite.

## Library

- [REPO Suite Core](libs/repo-suite-core.md)

## Mods

- [End Screen Summary](mods/end-screen-summary.md)
- [Shrink Cart](mods/shrink-cart.md)
- [Health Regen](mods/health-regen.md)
- [Stamina Regen](mods/stamina-regen.md)
- [Shared Health Packs](mods/shared-health-packs.md)
- [Revive Head](mods/revive-head.md)
- [More Players](mods/more-players.md)
- [Late Join](mods/late-join.md)
- [Shared Team Upgrades](mods/shared-team-upgrades.md)
- [Ping System](mods/ping-system.md)
- [Safe Zone Protection](mods/safe-zone-protection.md)
- [Team Status HUD](mods/team-status-hud.md)
- [Spectator Tools](mods/spectator-tools.md)
- [Performance Guard](mods/performance-guard.md)
- [Extraction Control](mods/extraction-control.md)
- [Shop Improvements](mods/shop-improvements.md)
- [Inventory / Carry QoL](mods/inventory-carry-qol.md)
- [Flashlight QoL](mods/flashlight-qol.md)
- [Death Chat](mods/death-chat.md)

## Suite Rules

- Shared systems belong in REPO Suite Core.
- Mods should be thin feature modules on top of the core library.
- Prefer event-driven hooks over polling.
- Avoid repeated full-scene scans.
- Host state should be authoritative for config and multiplayer sync.
- Log failures clearly and make debug reports easy to copy.
