# Infini Mod Projects

Standalone Infini mod source projects live here.

Migrated projects:

- `InfiniEndScreenSummary`
- `InfiniExtractionControl`
- `InfiniFlashlightQol`
- `InfiniHealthRegen`
- `InfiniInventoryCarryQol`
- `InfiniLateJoin`
- `InfiniMorePlayers`
- `InfiniPingSystem`
- `InfiniPerformanceGuard`
- `InfiniReviveHead`
- `InfiniSafeZoneProtection`
- `InfiniSharedHealthPacks`
- `InfiniSharedTeamUpgrades`
- `InfiniShopImprovements`
- `InfiniShrinkCart`
- `InfiniSpectatorTools`
- `InfiniStaminaRegen`
- `InfiniTeamStatusHud`
- `InfiniDeathChat`

Keep shared logic in `REPOSuite.Core`/`InfiniCore`; standalone mod projects should only contain their BepInEx entrypoint, Harmony patches, and module-specific runtime glue.

Some migrated projects are diagnostic shells until safe R.E.P.O. runtime hooks are verified. Their plugin logs explicitly state what is disabled.
