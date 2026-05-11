using System.Linq;
using REPOSuite.Core.Configuration;
using REPOSuite.Core.Modules;
using Xunit;

namespace REPOSuite.Core.Tests.Configuration;

public sealed class ModuleConfigSnapshotTests
{
    [Fact]
    public void DefaultForCatalogDisablesGameplayModules()
    {
        var snapshot = SuiteConfigSnapshot.DefaultFor(SuiteModuleCatalog.All);

        Assert.Equal(16, snapshot.Modules.Count);
        Assert.All(snapshot.Modules, module => Assert.False(module.IsEnabled));
    }

    [Fact]
    public void EnableReturnsNewSnapshotWithoutChangingOriginal()
    {
        var original = SuiteConfigSnapshot.DefaultFor(SuiteModuleCatalog.All);

        var updated = original.WithModuleEnabled(SuiteModuleId.HealthRegen, true);

        Assert.False(original.GetModule(SuiteModuleId.HealthRegen).IsEnabled);
        Assert.True(updated.GetModule(SuiteModuleId.HealthRegen).IsEnabled);
    }

    [Fact]
    public void GetEnabledModuleIdsReturnsEnabledIdsOnly()
    {
        var snapshot = SuiteConfigSnapshot.DefaultFor(SuiteModuleCatalog.All)
            .WithModuleEnabled(SuiteModuleId.HealthRegen, true)
            .WithModuleEnabled(SuiteModuleId.StaminaRegen, true);

        var enabled = snapshot.GetEnabledModuleIds().ToArray();

        Assert.Equal(new[] { SuiteModuleId.HealthRegen, SuiteModuleId.StaminaRegen }, enabled);
    }
}
