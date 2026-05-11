using REPOSuite.Core.Upgrades;
using Xunit;

namespace REPOSuite.Core.Tests.Upgrades;

public sealed class TeamUpgradeStateTests
{
    [Fact]
    public void ApplyUpgradeIncreasesLevelOncePerEventId()
    {
        var state = new TeamUpgradeState();

        Assert.True(state.ApplyUpgrade("health", "purchase-1", levels: 1));
        Assert.False(state.ApplyUpgrade("health", "purchase-1", levels: 1));

        Assert.Equal(1, state.GetLevel("health"));
    }

    [Theory]
    [InlineData("player-health", "playerUpgradeHealth")]
    [InlineData("player-energy", "playerUpgradeStamina")]
    [InlineData("player-sprint-speed", "playerUpgradeSpeed")]
    [InlineData("player-grab-strength", "playerUpgradeStrength")]
    [InlineData("player-grab-range", "playerUpgradeRange")]
    [InlineData("player-extra-jump", "playerUpgradeExtraJump")]
    public void NormalizeUpgradeKeyMapsKnownPatchAliasesToStatsKeys(string alias, string expected)
    {
        Assert.Equal(expected, TeamUpgradeState.NormalizeUpgradeKey(alias));
    }

    [Fact]
    public void ApplyUpgradeCombinesAliasAndStatsKeyLevels()
    {
        var state = new TeamUpgradeState();

        state.ApplyUpgrade("player-health", "purchase-1", levels: 1);
        state.ApplyUpgrade("playerUpgradeHealth", "purchase-2", levels: 1);

        Assert.Equal(2, state.GetLevel("playerUpgradeHealth"));
        Assert.Equal(2, state.GetLevel("player-health"));
        Assert.Equal("playerUpgradeHealth:2", state.CreateSummary());
    }

    [Fact]
    public void ApplyUpgradeClampsNegativeLevelsToZero()
    {
        var state = new TeamUpgradeState();

        state.ApplyUpgrade("energy", "purchase-1", levels: -5);

        Assert.Equal(0, state.GetLevel("energy"));
    }

    [Fact]
    public void MergeFromHostKeepsHighestKnownLevel()
    {
        var local = new TeamUpgradeState();
        local.ApplyUpgrade("health", "local-1", levels: 1);

        var host = new TeamUpgradeSnapshot(new[]
        {
            new TeamUpgradeLevel("health", 3),
            new TeamUpgradeLevel("energy", 2)
        });

        local.MergeFromHost(host);

        Assert.Equal(3, local.GetLevel("health"));
        Assert.Equal(2, local.GetLevel("energy"));
    }

    [Fact]
    public void SnapshotRoundTripsDeterministically()
    {
        var state = new TeamUpgradeState();
        state.ApplyUpgrade("energy", "purchase-2", levels: 2);
        state.ApplyUpgrade("health", "purchase-1", levels: 1);

        var serialized = TeamUpgradeSnapshotSerializer.Serialize(state.CreateSnapshot());
        var roundTripped = TeamUpgradeSnapshotSerializer.Deserialize(serialized);

        Assert.Equal("energy=2\nhealth=1", serialized);
        Assert.Equal(2, roundTripped.GetLevel("energy"));
        Assert.Equal(1, roundTripped.GetLevel("health"));
    }

    [Fact]
    public void CreateSummaryFormatsEmptyAndKnownUpgrades()
    {
        var empty = new TeamUpgradeState();
        var state = new TeamUpgradeState();
        state.ApplyUpgrade("energy", "purchase-2", levels: 2);
        state.ApplyUpgrade("health", "purchase-1", levels: 1);

        Assert.Equal("none", empty.CreateSummary());
        Assert.Equal("energy:2, health:1", state.CreateSummary());
    }
}
