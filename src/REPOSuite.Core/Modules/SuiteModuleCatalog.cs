using System;
using System.Collections.Generic;
using System.Linq;

namespace REPOSuite.Core.Modules;

public static class SuiteModuleCatalog
{
    private static readonly ModuleDescriptor[] Modules =
    {
        ModuleDescriptor.Create(SuiteModuleId.EndScreenSummary, "End Screen Summary", "Shows reliable end-of-level summary stats."),
        ModuleDescriptor.Create(SuiteModuleId.ShrinkCart, "Shrink Cart", "Shrinks and protects valuables inside C.A.R.T."),
        ModuleDescriptor.Create(SuiteModuleId.HealthRegen, "Health Regen", "Adds configurable passive health regeneration."),
        ModuleDescriptor.Create(SuiteModuleId.StaminaRegen, "Stamina Regen", "Adds configurable stamina regeneration."),
        ModuleDescriptor.Create(SuiteModuleId.SharedHealthPacks, "Shared Health Packs", "Shares health pack healing across the team."),
        ModuleDescriptor.Create(SuiteModuleId.ReviveHead, "Revive Head", "Revives dead players when their head reaches configured zones."),
        ModuleDescriptor.Create(SuiteModuleId.MorePlayers, "More Players", "Supports larger lobbies with diagnostics."),
        ModuleDescriptor.Create(SuiteModuleId.LateJoin, "Late Join", "Diagnostic package for verified late-join sync work."),
        ModuleDescriptor.Create(SuiteModuleId.SharedTeamUpgrades, "Shared Team Upgrades", "Shares and syncs team upgrade state."),
        ModuleDescriptor.Create(SuiteModuleId.PingSystem, "Ping System", "Enhances verified built-in item pings."),
        ModuleDescriptor.Create(SuiteModuleId.SafeZoneProtection, "Safe Zone Protection", "Protects players and valuables in configured safe zones."),
        ModuleDescriptor.Create(SuiteModuleId.TeamStatusHud, "Team Status HUD", "Shows compact team status and debug information."),
        ModuleDescriptor.Create(SuiteModuleId.SpectatorTools, "Spectator Tools", "Improves spectator camera and status information."),
        ModuleDescriptor.Create(SuiteModuleId.PerformanceGuard, "Performance Guard", "Detects failed hooks and risky runtime behavior."),
        ModuleDescriptor.Create(SuiteModuleId.ExtractionControl, "Extraction Control", "Prevents accidental extraction with readiness checks."),
        ModuleDescriptor.Create(SuiteModuleId.ShopImprovements, "Shop Improvements", "Improves shop visibility and state sync."),
        ModuleDescriptor.Create(SuiteModuleId.InventoryCarryQol, "Inventory / Carry QoL", "Diagnostic package for inventory and carry policy work."),
        ModuleDescriptor.Create(SuiteModuleId.FlashlightQol, "Flashlight QoL", "Adds configurable flashlight behavior."),
        ModuleDescriptor.Create(SuiteModuleId.DeathChat, "Death Chat", "Diagnostic package for verified dead-player communication work.")
    };

    public static IReadOnlyList<ModuleDescriptor> All => Modules;

    public static ModuleDescriptor Find(SuiteModuleId id)
    {
        var descriptor = Modules.FirstOrDefault(module => module.Id == id);
        if (descriptor is null)
        {
            throw new ArgumentOutOfRangeException(nameof(id), id, "Unknown suite module id.");
        }

        return descriptor;
    }
}
