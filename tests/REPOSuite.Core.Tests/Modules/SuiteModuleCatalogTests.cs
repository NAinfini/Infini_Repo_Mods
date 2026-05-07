using System;
using System.Linq;
using REPOSuite.Core.Modules;
using Xunit;

namespace REPOSuite.Core.Tests.Modules;

public sealed class SuiteModuleCatalogTests
{
    [Fact]
    public void AllReturnsEveryPlannedModuleExactlyOnce()
    {
        var modules = SuiteModuleCatalog.All.ToArray();
        var ids = modules.Select(module => module.Id).ToArray();

        Assert.Equal(19, modules.Length);
        Assert.Equal(ids.Distinct().Count(), ids.Length);
        Assert.Equal(Enum.GetValues<SuiteModuleId>().OrderBy(id => id), ids.OrderBy(id => id));
    }

    [Fact]
    public void AllModulesHaveDisplayNamesAndDescriptions()
    {
        foreach (var module in SuiteModuleCatalog.All)
        {
            Assert.False(string.IsNullOrWhiteSpace(module.DisplayName));
            Assert.False(string.IsNullOrWhiteSpace(module.Description));
        }
    }

    [Fact]
    public void FindReturnsDescriptorById()
    {
        var descriptor = SuiteModuleCatalog.Find(SuiteModuleId.TeamStatusHud);

        Assert.Equal("Team Status HUD", descriptor.DisplayName);
    }
}
