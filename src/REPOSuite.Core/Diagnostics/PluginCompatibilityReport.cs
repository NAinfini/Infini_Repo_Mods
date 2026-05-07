using System;
using System.Collections.Generic;
using System.Linq;

namespace REPOSuite.Core.Diagnostics;

public sealed class PluginCompatibilityReport
{
    private PluginCompatibilityReport(IReadOnlyList<string> issues)
    {
        Issues = issues;
    }

    public bool IsCompatible => Issues.Count == 0;

    public IReadOnlyList<string> Issues { get; }

    public static PluginCompatibilityReport Compare(
        IEnumerable<InstalledPluginInfo> localPlugins,
        IEnumerable<InstalledPluginInfo> hostPlugins)
    {
        if (localPlugins is null)
        {
            throw new ArgumentNullException(nameof(localPlugins));
        }

        if (hostPlugins is null)
        {
            throw new ArgumentNullException(nameof(hostPlugins));
        }

        var localByGuid = localPlugins
            .GroupBy(plugin => plugin.Guid, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);
        var issues = new List<string>();

        foreach (var hostPlugin in hostPlugins.OrderBy(plugin => plugin.Guid, StringComparer.Ordinal))
        {
            if (!localByGuid.TryGetValue(hostPlugin.Guid, out var localPlugin))
            {
                issues.Add($"Missing local plugin {hostPlugin.Name} ({hostPlugin.Guid}) required by host version {hostPlugin.Version}.");
                continue;
            }

            if (!string.Equals(localPlugin.Version, hostPlugin.Version, StringComparison.Ordinal))
            {
                issues.Add($"Version mismatch for {hostPlugin.Name} ({hostPlugin.Guid}): local {localPlugin.Version}, host {hostPlugin.Version}.");
            }
        }

        return new PluginCompatibilityReport(issues);
    }
}
