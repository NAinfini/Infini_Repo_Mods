using System;
using REPOSuite.Core.Modules;
using Xunit;

namespace REPOSuite.Core.Tests.Modules;

public sealed class ModuleDescriptorTests
{
    [Fact]
    public void CreateRejectsEmptyDisplayName()
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            ModuleDescriptor.Create(SuiteModuleId.ShrinkCart, string.Empty, "Shrinks valuables in carts."));

        Assert.Contains("displayName", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void CreateRejectsEmptyDescription()
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            ModuleDescriptor.Create(SuiteModuleId.ShrinkCart, "Shrink Cart", " "));

        Assert.Contains("description", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void CreateStoresStableModuleDetails()
    {
        var descriptor = ModuleDescriptor.Create(
            SuiteModuleId.ShrinkCart,
            "Shrink Cart",
            "Shrinks valuables in carts.");

        Assert.Equal(SuiteModuleId.ShrinkCart, descriptor.Id);
        Assert.Equal("Shrink Cart", descriptor.DisplayName);
        Assert.Equal("Shrinks valuables in carts.", descriptor.Description);
    }

    [Fact]
    public void StableModuleIdsIncludeInitialSuiteModules()
    {
        Assert.Equal(1, (int)SuiteModuleId.EndScreenSummary);
        Assert.Equal(2, (int)SuiteModuleId.ShrinkCart);
        Assert.Equal(3, (int)SuiteModuleId.HealthRegen);
        Assert.Equal(4, (int)SuiteModuleId.StaminaRegen);
        Assert.Equal(5, (int)SuiteModuleId.SharedHealthPacks);
        Assert.Equal(6, (int)SuiteModuleId.ReviveHead);
        Assert.Equal(7, (int)SuiteModuleId.MorePlayers);
        Assert.Equal(8, (int)SuiteModuleId.LateJoin);
        Assert.Equal(9, (int)SuiteModuleId.SharedTeamUpgrades);
        Assert.Equal(10, (int)SuiteModuleId.PingSystem);
        Assert.Equal(11, (int)SuiteModuleId.SafeZoneProtection);
        Assert.Equal(12, (int)SuiteModuleId.TeamStatusHud);
        Assert.Equal(13, (int)SuiteModuleId.SpectatorTools);
        Assert.Equal(14, (int)SuiteModuleId.PerformanceGuard);
        Assert.Equal(15, (int)SuiteModuleId.ExtractionControl);
        Assert.Equal(16, (int)SuiteModuleId.ShopImprovements);
        Assert.Equal(17, (int)SuiteModuleId.InventoryCarryQol);
        Assert.Equal(18, (int)SuiteModuleId.FlashlightQol);
        Assert.Equal(19, (int)SuiteModuleId.DeathChat);
    }
}
