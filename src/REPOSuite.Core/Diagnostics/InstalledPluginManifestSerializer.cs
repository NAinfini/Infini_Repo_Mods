using System;
using System.Collections.Generic;
using System.Linq;

namespace REPOSuite.Core.Diagnostics;

public static class InstalledPluginManifestSerializer
{
    private const char PluginSeparator = '\n';
    private const char FieldSeparator = '\t';

    public static string Serialize(IEnumerable<InstalledPluginInfo> plugins)
    {
        if (plugins is null)
        {
            throw new ArgumentNullException(nameof(plugins));
        }

        return string.Join(
            PluginSeparator.ToString(),
            plugins
                .OrderBy(plugin => plugin.Guid, StringComparer.Ordinal)
                .Select(plugin => $"{Escape(plugin.Guid)}{FieldSeparator}{Escape(plugin.Name)}{FieldSeparator}{Escape(plugin.Version)}"));
    }

    public static IReadOnlyList<InstalledPluginInfo> Deserialize(string manifest)
    {
        if (string.IsNullOrWhiteSpace(manifest))
        {
            return Array.Empty<InstalledPluginInfo>();
        }

        var plugins = new List<InstalledPluginInfo>();
        var lines = manifest.Split(new[] { PluginSeparator }, StringSplitOptions.RemoveEmptyEntries);
        foreach (var line in lines)
        {
            var fields = line.Split(FieldSeparator);
            if (fields.Length != 3)
            {
                continue;
            }

            plugins.Add(new InstalledPluginInfo(
                Unescape(fields[0]),
                Unescape(fields[1]),
                Unescape(fields[2])));
        }

        return plugins;
    }

    private static string Escape(string value)
    {
        return value.Replace("\\", "\\\\").Replace("\t", "\\t").Replace("\n", "\\n");
    }

    private static string Unescape(string value)
    {
        return value.Replace("\\n", "\n").Replace("\\t", "\t").Replace("\\\\", "\\");
    }
}
