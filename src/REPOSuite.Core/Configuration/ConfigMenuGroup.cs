using System.Collections.Generic;

namespace REPOSuite.Core.Configuration;

public sealed class ConfigMenuGroup
{
    public ConfigMenuGroup(string pluginName, IReadOnlyList<ConfigMenuSection> sections)
    {
        PluginName = pluginName;
        Sections = sections;
    }

    public string PluginName { get; }

    public IReadOnlyList<ConfigMenuSection> Sections { get; }
}
