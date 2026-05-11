using REPOSuite.Core.Configuration;

namespace REPOSuite.Core.Tests.Configuration;

public sealed class ConfigMenuModelTests
{
    [Fact]
    public void BuildGroups_OrdersSectionsAndSettings()
    {
        var entries = new[]
        {
            new ConfigMenuEntry("ModB", "Gameplay", "Enabled", typeof(bool), true, null, null),
            new ConfigMenuEntry("ModA", "General", "Amount", typeof(float), 1.5f, 0f, 5f),
            new ConfigMenuEntry("ModA", "General", "Enabled", typeof(bool), true, null, null)
        };

        var groups = ConfigMenuModel.BuildGroups(entries).ToArray();

        Assert.Equal(new[] { "ModA", "ModB" }, groups.Select(group => group.PluginName));
        Assert.Equal(new[] { "Amount", "Enabled" }, groups[0].Sections.Single().Entries.Select(entry => entry.Key));
    }

    [Fact]
    public void RangeText_FormatsNumericRange()
    {
        var model = new ConfigMenuEntry("InfiniTest", "General", "Speed", typeof(float), 1f, 0.5f, 3f);

        Assert.Equal("0.5 - 3", model.RangeText);
    }

    [Fact]
    public void BuildGroups_ExcludesHiddenEntries()
    {
        var entries = new[]
        {
            new ConfigMenuEntry("InfiniTest", "General", "Visible", typeof(bool), true, null, null),
            new ConfigMenuEntry("InfiniTest", "General", "Hidden", typeof(bool), true, null, null, hidden: true)
        };

        var group = ConfigMenuModel.BuildGroups(entries).Single();

        Assert.Equal("Visible", group.Sections.Single().Entries.Single().Key);
    }

    [Fact]
    public void BuildSummaryCountsGroupsSettingsAndEnabledModules()
    {
        var groups = ConfigMenuModel.BuildGroups(new[]
        {
            new ConfigMenuEntry("InfiniA", "General", "Enabled", typeof(bool), true, null, null),
            new ConfigMenuEntry("InfiniA", "General", "Amount", typeof(float), 1.5f, 0f, 5f),
            new ConfigMenuEntry("InfiniB", "General", "Enabled", typeof(bool), false, null, null)
        });

        var summary = ConfigMenuModel.BuildSummary(groups);

        Assert.Equal(2, summary.ModuleCount);
        Assert.Equal(3, summary.SettingCount);
        Assert.Equal(1, summary.EnabledModuleCount);
        Assert.Equal("1 / 2 enabled", summary.EnabledModulesText);
    }

    [Fact]
    public void FilterGroupsMatchesPluginSectionOrKey()
    {
        var groups = ConfigMenuModel.BuildGroups(new[]
        {
            new ConfigMenuEntry("InfiniHud", "Display", "ShowNavigation", typeof(bool), true, null, null),
            new ConfigMenuEntry("InfiniShop", "Economy", "UpgradePriceMultiplier", typeof(float), 1f, 0f, 5f)
        });

        var filtered = ConfigMenuModel.FilterGroups(groups, "nav").Single();

        Assert.Equal("InfiniHud", filtered.PluginName);
        Assert.Equal("ShowNavigation", filtered.Sections.Single().Entries.Single().Key);
    }

    [Fact]
    public void OptionText_FormatsAcceptedOptions()
    {
        var model = new ConfigMenuEntry(
            "InfiniTest",
            "General",
            "Mode",
            typeof(string),
            "Fast",
            null,
            null,
            options: new[] { "Safe", "Fast" });

        Assert.True(model.HasOptions);
        Assert.Equal("Safe / Fast", model.OptionText);
    }

    [Fact]
    public void OptionText_EmptyWhenOptionsAreMissing()
    {
        var model = new ConfigMenuEntry("InfiniTest", "General", "Name", typeof(string), "Crew", null, null);

        Assert.False(model.HasOptions);
        Assert.Equal(string.Empty, model.OptionText);
    }
}
