using System;
using System.Collections.Generic;
using System.Text;
using REPOSuite.Core.Logging;
using REPOSuite.Core.Runtime;

namespace REPOSuite.Core.Diagnostics;

public sealed class DebugReportBuilder
{
    private readonly List<string> _enabledModules = new();
    private readonly List<string> _disabledModules = new();
    private readonly List<string> _installedPlugins = new();
    private readonly List<RuntimeCallbackFailure> _runtimeCallbackFailures = new();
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

    public DebugReportBuilder WithDisabledModule(string moduleName, string reason)
    {
        if (!string.IsNullOrWhiteSpace(moduleName))
        {
            var normalizedReason = string.IsNullOrWhiteSpace(reason) ? "No reason provided." : reason.Trim();
            _disabledModules.Add($"{moduleName.Trim()}: {normalizedReason}");
        }

        return this;
    }

    public DebugReportBuilder WithInstalledPlugin(string plugin)
    {
        if (!string.IsNullOrWhiteSpace(plugin))
        {
            _installedPlugins.Add(plugin.Trim());
        }

        return this;
    }

    public DebugReportBuilder WithLogger(SuiteLogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        return this;
    }

    public DebugReportBuilder WithRuntimeCallbackFailures(RuntimeCallbackFailureTracker tracker)
    {
        if (tracker is null)
        {
            throw new ArgumentNullException(nameof(tracker));
        }

        _runtimeCallbackFailures.Clear();
        _runtimeCallbackFailures.AddRange(tracker.GetRecentFailures());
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
        builder.AppendLine("Disabled Modules:");

        if (_disabledModules.Count == 0)
        {
            builder.AppendLine("- none");
        }
        else
        {
            foreach (var module in _disabledModules)
            {
                builder.AppendLine($"- {module}");
            }
        }

        builder.AppendLine();
        builder.AppendLine("Installed Plugins:");

        if (_installedPlugins.Count == 0)
        {
            builder.AppendLine("- none");
        }
        else
        {
            foreach (var plugin in _installedPlugins)
            {
                builder.AppendLine($"- {plugin}");
            }
        }

        builder.AppendLine();
        builder.AppendLine("Runtime Callback Failures:");

        if (_runtimeCallbackFailures.Count == 0)
        {
            builder.AppendLine("- none");
        }
        else
        {
            foreach (var failure in _runtimeCallbackFailures)
            {
                builder.AppendLine($"- {failure.Phase} {failure.Handler} {failure.ExceptionType} x{failure.Count}: {failure.Message}");
            }
        }

        builder.AppendLine();
        builder.AppendLine("Recent Logs:");

        var entries = _logger?.GetRecentEntries() ?? Array.Empty<SuiteLogEntry>();
        var warnings = 0;
        var errors = 0;

        foreach (var entry in entries)
        {
            if (entry.Level == SuiteLogLevel.Warning)
            {
                warnings++;
            }
            else if (entry.Level == SuiteLogLevel.Error)
            {
                errors++;
            }
        }

        builder.AppendLine($"Warnings: {warnings}");
        builder.AppendLine($"Errors: {errors}");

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
