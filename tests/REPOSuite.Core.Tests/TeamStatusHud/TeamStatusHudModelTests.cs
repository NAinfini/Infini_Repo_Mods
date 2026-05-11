using REPOSuite.Core.TeamStatusHud;

namespace REPOSuite.Core.Tests.TeamStatusHud;

public sealed class TeamStatusHudModelTests
{
    [Fact]
    public void BuildClampsRemainingMapValueAfterCartAndExtraction()
    {
        var model = TeamStatusHudModel.Build(
            alivePlayers: 6,
            totalPlayers: 8,
            mapValue: 10000,
            cartValue: 2400,
            extractionValue: 3100,
            extractionGoal: 8000);

        Assert.Equal(4500, model.RemainingMapValue);
        Assert.Equal(0.3875f, model.ExtractionProgress);
        Assert.Equal(0.6875f, model.LootPipelineProgress);
    }

    [Fact]
    public void BuildNeverReportsNegativeRemainingMapValue()
    {
        var model = TeamStatusHudModel.Build(
            alivePlayers: 3,
            totalPlayers: 4,
            mapValue: 1000,
            cartValue: 800,
            extractionValue: 700,
            extractionGoal: 1000);

        Assert.Equal(0, model.RemainingMapValue);
    }

    [Fact]
    public void BuildFormatsCompactHudLines()
    {
        var model = TeamStatusHudModel.Build(
            alivePlayers: 5,
            totalPlayers: 7,
            mapValue: 12000,
            cartValue: 3500,
            extractionValue: 4500,
            extractionGoal: 9000);

        Assert.Equal("5 / 7 alive", model.AliveText);
        Assert.Equal("$3,500", model.CartText);
        Assert.Equal("$4,500 / $9,000", model.ExtractionText);
        Assert.Equal("$4,000", model.RemainingMapText);
    }

    [Fact]
    public void BuildFormatsLootPipelineProgressText()
    {
        var model = TeamStatusHudModel.Build(
            alivePlayers: 5,
            totalPlayers: 7,
            mapValue: 12000,
            cartValue: 3500,
            extractionValue: 4500,
            extractionGoal: 9000);

        Assert.Equal("89%", model.LootPipelineProgressText);
    }
}
