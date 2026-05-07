using REPOSuite.Core.EndScreen;
using Xunit;

namespace REPOSuite.Core.Tests.EndScreen;

public sealed class LevelSummaryTrackerTests
{
    [Fact]
    public void RecordEnemyDamageAccumulatesPerPlayer()
    {
        var tracker = new LevelSummaryTracker();

        tracker.RecordEnemyDamage("alice", 100);
        tracker.RecordEnemyDamage("alice", 25);
        tracker.RecordEnemyDamage("bob", 50);

        var summary = tracker.BuildSummary(elapsedSeconds: 90);

        Assert.Equal(125, summary.GetPlayer("alice").EnemyDamage);
        Assert.Equal(50, summary.GetPlayer("bob").EnemyDamage);
    }

    [Fact]
    public void RecordValuableExtractedAccumulatesCountAndValuePerPlayer()
    {
        var tracker = new LevelSummaryTracker();

        tracker.RecordValuableExtracted("alice", value: 500);
        tracker.RecordValuableExtracted("alice", value: 250);

        var player = tracker.BuildSummary(elapsedSeconds: 30).GetPlayer("alice");

        Assert.Equal(2, player.ValuablesExtracted);
        Assert.Equal(750, player.ValueExtracted);
    }

    [Fact]
    public void RecordValueLostClampsNegativeAmountsToZero()
    {
        var tracker = new LevelSummaryTracker();

        tracker.RecordValueLost("alice", -10);

        Assert.Equal(0, tracker.BuildSummary(elapsedSeconds: 0).GetPlayer("alice").ValueLost);
    }

    [Fact]
    public void RecordDeathsAndDamageTakenAccumulatesPerPlayer()
    {
        var tracker = new LevelSummaryTracker();

        tracker.RecordDeath("alice");
        tracker.RecordDeath("alice");
        tracker.RecordDamageTaken("alice", 45);

        var player = tracker.BuildSummary(elapsedSeconds: 10).GetPlayer("alice");

        Assert.Equal(2, player.Deaths);
        Assert.Equal(45, player.DamageTaken);
    }

    [Fact]
    public void BuildSummaryClampsNegativeElapsedTimeToZero()
    {
        var tracker = new LevelSummaryTracker();

        var summary = tracker.BuildSummary(elapsedSeconds: -10);

        Assert.Equal(0, summary.ElapsedSeconds);
    }

    [Fact]
    public void FormatterShowsPerPlayerStatsWithoutTeamTotals()
    {
        var tracker = new LevelSummaryTracker();
        tracker.RecordEnemyDamage("alice", 2450);
        tracker.RecordEnemyKill("alice");
        tracker.RecordValuableExtracted("alice", value: 300);
        tracker.RecordValueLost("alice", valueLost: 75);
        tracker.RecordDeath("alice");
        tracker.RecordDamageTaken("alice", 40);

        var text = LevelSummaryFormatter.FormatPlainText(tracker.BuildSummary(elapsedSeconds: 125));

        Assert.Contains("alice", text, StringComparison.Ordinal);
        Assert.Contains("Enemy Damage: 2450 dmg", text, StringComparison.Ordinal);
        Assert.Contains("Enemies Killed: 1", text, StringComparison.Ordinal);
        Assert.Contains("Valuables Extracted: 1", text, StringComparison.Ordinal);
        Assert.Contains("Value Lost: 75", text, StringComparison.Ordinal);
        Assert.Contains("Deaths: 1", text, StringComparison.Ordinal);
        Assert.Contains("Damage Taken: 40", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Total Enemy Damage", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Total Valuables", text, StringComparison.Ordinal);
    }
}
