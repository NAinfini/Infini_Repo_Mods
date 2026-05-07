using REPOSuite.Core.Diagnostics;
using Xunit;

namespace REPOSuite.Core.Tests.Diagnostics;

public sealed class PluginCompatibilityTests
{
    [Fact]
    public void CompareReportsMissingRequiredHostPlugin()
    {
        var local = new[]
        {
            new InstalledPluginInfo("nainf.repo.suite", "REPO Suite", "0.1.0")
        };
        var host = new[]
        {
            new InstalledPluginInfo("nainf.repo.suite", "REPO Suite", "0.1.0"),
            new InstalledPluginInfo("example.required", "Required Mod", "1.0.0")
        };

        var report = PluginCompatibilityReport.Compare(local, host);

        Assert.False(report.IsCompatible);
        Assert.Contains(report.Issues, issue => issue.Contains("Missing local plugin Required Mod", StringComparison.Ordinal));
    }

    [Fact]
    public void CompareReportsVersionMismatch()
    {
        var local = new[]
        {
            new InstalledPluginInfo("nainf.repo.suite", "REPO Suite", "0.1.0")
        };
        var host = new[]
        {
            new InstalledPluginInfo("nainf.repo.suite", "REPO Suite", "0.2.0")
        };

        var report = PluginCompatibilityReport.Compare(local, host);

        Assert.False(report.IsCompatible);
        Assert.Contains(report.Issues, issue => issue.Contains("Version mismatch for REPO Suite", StringComparison.Ordinal));
    }

    [Fact]
    public void SerializeRoundTripsInstalledPluginList()
    {
        var plugins = new[]
        {
            new InstalledPluginInfo("nainf.repo.suite", "REPO Suite", "0.1.0"),
            new InstalledPluginInfo("other.mod", "Other Mod", "2.0.0")
        };

        var serialized = InstalledPluginManifestSerializer.Serialize(plugins);
        var roundTripped = InstalledPluginManifestSerializer.Deserialize(serialized);

        Assert.Equal(2, roundTripped.Count);
        Assert.Equal("nainf.repo.suite", roundTripped[0].Guid);
        Assert.Equal("Other Mod", roundTripped[1].Name);
    }

    [Fact]
    public void JoinWatchdogReportsStuckAfterTimeout()
    {
        var watchdog = new JoinWatchdog(timeoutSeconds: 15);

        watchdog.Start(pressedAtSeconds: 10);

        Assert.False(watchdog.IsStuck(nowSeconds: 24.9f));
        Assert.True(watchdog.IsStuck(nowSeconds: 25.1f));
    }
}
