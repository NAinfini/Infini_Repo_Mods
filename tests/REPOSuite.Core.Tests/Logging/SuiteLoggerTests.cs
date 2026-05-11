using System;
using System.Linq;
using REPOSuite.Core.Diagnostics;
using REPOSuite.Core.Logging;
using REPOSuite.Core.Runtime;
using Xunit;

namespace REPOSuite.Core.Tests.Logging;

public sealed class SuiteLoggerTests
{
    [Fact]
    public void LogIgnoresEntriesBelowMinimumLevel()
    {
        var logger = new SuiteLogger(SuiteLogLevel.Warning, capacity: 10);

        logger.Info("Core", "ignored");
        logger.Warning("Core", "included");

        var entries = logger.GetRecentEntries().ToArray();

        Assert.Single(entries);
        Assert.Equal(SuiteLogLevel.Warning, entries[0].Level);
        Assert.Equal("[Core]", entries[0].ModuleTag);
        Assert.Equal("included", entries[0].Message);
    }

    [Fact]
    public void LogKeepsMostRecentEntriesWithinCapacity()
    {
        var logger = new SuiteLogger(SuiteLogLevel.Trace, capacity: 2);

        logger.Info("Core", "first");
        logger.Info("Core", "second");
        logger.Info("Core", "third");

        var entries = logger.GetRecentEntries().ToArray();

        Assert.Equal(2, entries.Length);
        Assert.Equal("second", entries[0].Message);
        Assert.Equal("third", entries[1].Message);
    }

    [Fact]
    public void LogRejectsEmptyModuleName()
    {
        var logger = new SuiteLogger(SuiteLogLevel.Info, capacity: 10);

        var exception = Assert.Throws<ArgumentException>(() => logger.Info(" ", "message"));

        Assert.Contains("moduleName", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void DebugReportIncludesSuiteContextAndRecentLogs()
    {
        var logger = new SuiteLogger(SuiteLogLevel.Debug, capacity: 10);
        logger.Error("Hooks", "Enemy damage hook was not found.");

        var report = new DebugReportBuilder()
            .WithSuiteVersion("0.1.0")
            .WithGameVersion("0.4")
            .WithBepInExVersion("5.4.2305")
            .WithEnabledModule("Shrink Cart")
            .WithEnabledModule("End Screen Summary")
            .WithLogger(logger)
            .Build();

        Assert.Contains("Suite Version: 0.1.0", report, StringComparison.Ordinal);
        Assert.Contains("Game Version: 0.4", report, StringComparison.Ordinal);
        Assert.Contains("BepInEx Version: 5.4.2305", report, StringComparison.Ordinal);
        Assert.Contains("- Shrink Cart", report, StringComparison.Ordinal);
        Assert.Contains("- End Screen Summary", report, StringComparison.Ordinal);
        Assert.Contains("[Hooks] ERROR Enemy damage hook was not found.", report, StringComparison.Ordinal);
    }

    [Fact]
    public void DebugReportIncludesWarningsAndErrorsSummary()
    {
        var logger = new SuiteLogger(SuiteLogLevel.Trace, capacity: 10);
        logger.Info("Core", "started");
        logger.Warning("Hooks", "Duplicate module descriptor detected.");
        logger.Error("Hooks", "Extraction hook failed.");

        var report = new DebugReportBuilder()
            .WithLogger(logger)
            .Build();

        Assert.Contains("Warnings: 1", report, StringComparison.Ordinal);
        Assert.Contains("Errors: 1", report, StringComparison.Ordinal);
    }

    [Fact]
    public void DebugReportIncludesDisabledModulesWithReasons()
    {
        var report = new DebugReportBuilder()
            .WithEnabledModule("Health Regen")
            .WithDisabledModule("Late Join", "Waiting for verified R.E.P.O. 0.4 gameplay hooks.")
            .Build();

        Assert.Contains("Enabled Modules:", report, StringComparison.Ordinal);
        Assert.Contains("- Health Regen", report, StringComparison.Ordinal);
        Assert.Contains("Disabled Modules:", report, StringComparison.Ordinal);
        Assert.Contains("- Late Join: Waiting for verified R.E.P.O. 0.4 gameplay hooks.", report, StringComparison.Ordinal);
    }

    [Fact]
    public void DebugReportIncludesInstalledPlugins()
    {
        var report = new DebugReportBuilder()
            .WithInstalledPlugin("REPO Suite (nainf.repo.suite) 0.1.0")
            .Build();

        Assert.Contains("Installed Plugins:", report, StringComparison.Ordinal);
        Assert.Contains("- REPO Suite (nainf.repo.suite) 0.1.0", report, StringComparison.Ordinal);
    }

    [Fact]
    public void DebugReportIncludesRuntimeCallbackFailures()
    {
        var tracker = new RuntimeCallbackFailureTracker(capacity: 4);
        tracker.RecordFailure("OnGUI", "InfiniConfig.Draw", "InvalidOperationException", "boom");

        var report = new DebugReportBuilder()
            .WithRuntimeCallbackFailures(tracker)
            .Build();

        Assert.Contains("Runtime Callback Failures:", report, StringComparison.Ordinal);
        Assert.Contains("- OnGUI InfiniConfig.Draw InvalidOperationException x1: boom", report, StringComparison.Ordinal);
    }
}
