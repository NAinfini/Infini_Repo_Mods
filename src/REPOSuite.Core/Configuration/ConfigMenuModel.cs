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

    public static ConfigMenuSummary BuildSummary(IEnumerable<ConfigMenuGroup> groups)
    {
        var groupArray = groups.ToArray();
        var settingCount = groupArray.Sum(group => group.Sections.Sum(section => section.Entries.Count));
        var enabledCount = groupArray.Count(IsEnabledGroup);
        return new ConfigMenuSummary(groupArray.Length, settingCount, enabledCount);
    }

    public static IReadOnlyList<ConfigMenuGroup> FilterGroups(IEnumerable<ConfigMenuGroup> groups, string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return groups.ToArray();
        }

        var normalized = query!.Trim().ToLowerInvariant();
        return groups
            .Select(group => new ConfigMenuGroup(
                group.PluginName,
                group.Sections
                    .Select(section => new ConfigMenuSection(
                        section.Name,
                        section.Entries
                            .Where(entry =>
                                Contains(entry.PluginName, normalized) ||
                                Contains(entry.Section, normalized) ||
                                Contains(entry.Key, normalized))
                            .ToArray()))
                    .Where(section => section.Entries.Count > 0)
                    .ToArray()))
            .Where(group => group.Sections.Count > 0 || Contains(group.PluginName, normalized))
            .ToArray();
    }

    private static bool IsEnabledGroup(ConfigMenuGroup group)
    {
        return group.Sections
            .SelectMany(section => section.Entries)
            .Any(entry => entry.Key == "Enabled" && entry.Value is bool enabled && enabled);
    }

    private static bool Contains(string value, string normalizedQuery)
    {
        return value.ToLowerInvariant().Contains(normalizedQuery);
    }
}
