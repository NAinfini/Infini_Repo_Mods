# Infini Mod Projects

Standalone Infini mod source projects live here.

Migrated projects:

- `InfiniEndScreenSummary`
- `InfiniExtractionControl`
- `InfiniFlashlightQol`
- `InfiniHealthRegen`
- `InfiniMorePlayers`
- `InfiniPerformanceGuard`
- `InfiniReviveHead`
- `InfiniSafeZoneProtection`
- `InfiniSharedHealthPacks`
- `InfiniSharedTeamUpgrades`
- `InfiniShopImprovements`
- `InfiniShrinkCart`
- `InfiniStaminaRegen`

Pending migration:

- `InfiniPingSystem`
- `InfiniLateJoin`
- `InfiniTeamStatusHud`
- `InfiniSpectatorTools`
- `InfiniInventoryCarryQol`
- `InfiniDeathChat`

Keep shared logic in `REPOSuite.Core`/`InfiniCore`; standalone mod projects should only contain their BepInEx entrypoint, Harmony patches, and module-specific runtime glue.
