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
}
