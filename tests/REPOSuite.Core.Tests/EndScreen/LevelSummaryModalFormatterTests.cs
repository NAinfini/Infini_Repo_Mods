using REPOSuite.Core.EndScreen;
using Xunit;

namespace REPOSuite.Core.Tests.EndScreen;

public sealed class LevelSummaryModalFormatterTests
{
    [Fact]
    public void FormatModalTextShowsCompactPerPlayerRows()
    {
        var summary = new LevelSummary(
            elapsedSeconds: 125,
            new[]
            {
                new LevelSummaryPlayerStats(
                    "alice",
                    enemiesKilled: 2,
                    enemyDamage: 2450,
                    valuablesExtracted: 18,
                    valueExtracted: 1200,
                    valueLost: 75,
                    deaths: 1,
                    damageTaken: 40)
            });

        var text = LevelSummaryModalFormatter.FormatModalText(summary);

        Assert.Contains("Level Summary", text, System.StringComparison.Ordinal);
        Assert.Contains("Time: 02:05", text, System.StringComparison.Ordinal);
        Assert.Contains("alice", text, System.StringComparison.Ordinal);
        Assert.Contains("Enemy Damage: 2450 dmg", text, System.StringComparison.Ordinal);
        Assert.Contains("Valuables Extracted: 18", text, System.StringComparison.Ordinal);
        Assert.Contains("Value Extracted: 1200", text, System.StringComparison.Ordinal);
        Assert.DoesNotContain("Total Enemy Damage", text, System.StringComparison.Ordinal);
    }

    [Fact]
    public void FormatModalTextShowsNoPlayerStatsWhenEmpty()
    {
        var summary = new LevelSummary(elapsedSeconds: 0, System.Array.Empty<LevelSummaryPlayerStats>());

        var text = LevelSummaryModalFormatter.FormatModalText(summary);

        Assert.Contains("No per-player stats recorded.", text, System.StringComparison.Ordinal);
    }
}
