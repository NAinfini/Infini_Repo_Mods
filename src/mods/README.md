# Infini Mod Projects

Standalone Infini mod source projects live here.

Migrated projects:

- `InfiniHealthRegen`
- `InfiniStaminaRegen`

Pending migration:

- `InfiniSharedHealthPacks`
- `InfiniReviveHead`
- `InfiniFlashlightQol`
- `InfiniExtractionControl`
- `InfiniPerformanceGuard`
- `InfiniSafeZoneProtection`
- `InfiniSharedTeamUpgrades`
- `InfiniShopImprovements`
- `InfiniEndScreenSummary`
- `InfiniShrinkCart`
- `InfiniPingSystem`
- `InfiniMorePlayers`
- `InfiniLateJoin`
- `InfiniTeamStatusHud`
- `InfiniSpectatorTools`
- `InfiniInventoryCarryQol`
- `InfiniDeathChat`

Keep shared logic in `REPOSuite.Core`/`InfiniCore`; standalone mod projects should only contain their BepInEx entrypoint, Harmony patches, and module-specific runtime glue.
