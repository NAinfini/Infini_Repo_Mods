using System;
using System.Linq;
using REPOSuite.Core.Modules;
using Xunit;

namespace REPOSuite.Core.Tests.Modules;

public sealed class ModuleRegistryTests
{
    [Fact]
    public void RegisterRejectsDuplicateModuleId()
    {
        var registry = new SuiteModuleRegistry();
        var descriptor = ModuleDescriptor.Create(
            SuiteModuleId.ShrinkCart,
            "Shrink Cart",
            "Shrinks valuables in carts.");

        registry.Register(SuiteModuleRegistration.Enabled(descriptor));

        var exception = Assert.Throws<InvalidOperationException>(() =>
            registry.Register(SuiteModuleRegistration.Enabled(descriptor)));

        Assert.Contains("ShrinkCart", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void GetEnabledModulesReturnsOnlyEnabledModules()
    {
        var registry = new SuiteModuleRegistry();
        var shrinkCart = ModuleDescriptor.Create(
            SuiteModuleId.ShrinkCart,
            "Shrink Cart",
            "Shrinks valuables in carts.");
        var deathChat = ModuleDescriptor.Create(
            SuiteModuleId.DeathChat,
            "Death Chat",
            "Allows dead-player communication.");

        registry.Register(SuiteModuleRegistration.Enabled(shrinkCart));
        registry.Register(SuiteModuleRegistration.Disabled(deathChat, "Disabled by config."));

        var enabled = registry.GetEnabledModules().ToArray();

        Assert.Single(enabled);
        Assert.Equal(SuiteModuleId.ShrinkCart, enabled[0].Descriptor.Id);
    }

    [Fact]
    public void GetDisabledModulesIncludesDisableReason()
    {
        var registry = new SuiteModuleRegistry();
        var descriptor = ModuleDescriptor.Create(
            SuiteModuleId.DeathChat,
            "Death Chat",
            "Allows dead-player communication.");

        registry.Register(SuiteModuleRegistration.Disabled(descriptor, "Disabled by config."));

        var disabled = registry.GetDisabledModules().ToArray();

        Assert.Single(disabled);
        Assert.Equal("Disabled by config.", disabled[0].DisableReason);
    }
}
