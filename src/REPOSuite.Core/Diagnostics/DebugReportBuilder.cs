using System;
using System.Collections.Generic;
using System.Text;
using REPOSuite.Core.Logging;

namespace REPOSuite.Core.Diagnostics;

public sealed class DebugReportBuilder
{
    private readonly List<string> _enabledModules = new();
    private SuiteLogger? _logger;
    private string _suiteVersion = "unknown";
    private string _gameVersion = "unknown";
    private string _bepInExVersion = "unknown";

    public DebugReportBuilder WithSuiteVersion(string suiteVersion)
    {
        _suiteVersion = NormalizeValue(suiteVersion);
        return this;
    }

    public DebugReportBuilder WithGameVersion(string gameVersion)
    {
        _gameVersion = NormalizeValue(gameVersion);
        return this;
    }

    public DebugReportBuilder WithBepInExVersion(string bepInExVersion)
    {
        _bepInExVersion = NormalizeValue(bepInExVersion);
        return this;
    }

    public DebugReportBuilder WithEnabledModule(string moduleName)
    {
        if (!string.IsNullOrWhiteSpace(moduleName))
        {
            _enabledModules.Add(moduleName.Trim());
        }

        return this;
    }

    public DebugReportBuilder WithLogger(SuiteLogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        return this;
    }

    public string Build()
    {
        var builder = new StringBuilder();
        builder.AppendLine("REPO Suite Debug Report");
        builder.AppendLine($"Suite Version: {_suiteVersion}");
        builder.AppendLine($"Game Version: {_gameVersion}");
        builder.AppendLine($"BepInEx Version: {_bepInExVersion}");
        builder.AppendLine();
        builder.AppendLine("Enabled Modules:");

        if (_enabledModules.Count == 0)
        {
            builder.AppendLine("- none");
        }
        else
        {
            foreach (var module in _enabledModules)
            {
                builder.AppendLine($"- {module}");
            }
        }

        builder.AppendLine();
        builder.AppendLine("Recent Logs:");

        var entries = _logger?.GetRecentEntries() ?? Array.Empty<SuiteLogEntry>();
        if (entries.Count == 0)
        {
            builder.AppendLine("- none");
        }
        else
        {
            foreach (var entry in entries)
            {
                builder.AppendLine($"{entry.ModuleTag} {entry.Level.ToString().ToUpperInvariant()} {entry.Message}");
            }
        }

        return builder.ToString();
    }

    private static string NormalizeValue(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? "unknown" : value.Trim();
    }
}
