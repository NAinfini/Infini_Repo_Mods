using REPOSuite.Core.EndScreen;
using Xunit;

namespace REPOSuite.Core.Tests.EndScreen;

public sealed class LevelSummaryScorecardTests
{
    [Fact]
    public void BuildAggregatesTeamHighlights()
    {
        var summary = new LevelSummary(
            elapsedSeconds: 125,
            new[]
            {
                new LevelSummaryPlayerStats("alice", 2, 240, 3, 1200, 50, 1, 40),
                new LevelSummaryPlayerStats("bob", 1, 100, 2, 800, 0, 0, 20)
            });

        var scorecard = LevelSummaryScorecard.Build(summary);

        Assert.Equal("02:05", scorecard.ElapsedText);
        Assert.Equal("$2,000", scorecard.TotalValueExtractedText);
        Assert.Equal("$50", scorecard.TotalValueLostText);
        Assert.Equal("3", scorecard.TotalKillsText);
        Assert.Equal("2", scorecard.PlayerCountText);
    }

    [Fact]
    public void BuildRanksRowsByValueThenKills()
    {
        var summary = new LevelSummary(
            elapsedSeconds: 0,
            new[]
            {
                new LevelSummaryPlayerStats("bob", 4, 400, 2, 800, 0, 0, 20),
                new LevelSummaryPlayerStats("alice", 1, 100, 3, 1200, 0, 0, 20)
            });

        var scorecard = LevelSummaryScorecard.Build(summary);

        Assert.Equal("alice", scorecard.Rows[0].PlayerId);
        Assert.Equal("bob", scorecard.Rows[1].PlayerId);
        Assert.Equal("$1,200", scorecard.Rows[0].ValueExtractedText);
    }
}
