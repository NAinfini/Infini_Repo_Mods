using System.Collections.Generic;
using System.Linq;

namespace REPOSuite.Core.Configuration;

public static class ConfigMenuModel
{
    public static IReadOnlyList<ConfigMenuGroup> BuildGroups(IEnumerable<ConfigMenuEntry> entries)
    {
        return entries
            .Where(entry => !entry.Hidden)
            .OrderBy(entry => entry.PluginName)
            .ThenBy(entry => entry.Section)
            .ThenBy(entry => entry.Key)
            .GroupBy(entry => entry.PluginName)
            .Select(pluginGroup => new ConfigMenuGroup(
                pluginGroup.Key,
                pluginGroup
                    .GroupBy(entry => entry.Section)
                    .Select(sectionGroup => new ConfigMenuSection(sectionGroup.Key, sectionGroup.ToArray()))
                    .ToArray()))
            .ToArray();
    }
}
