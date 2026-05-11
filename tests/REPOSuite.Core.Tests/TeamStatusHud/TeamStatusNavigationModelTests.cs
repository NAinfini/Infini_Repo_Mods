using REPOSuite.Core.TeamStatusHud;

namespace REPOSuite.Core.Tests.TeamStatusHud;

public sealed class TeamStatusNavigationModelTests
{
    [Fact]
    public void BuildReportsDistanceAndForwardBearing()
    {
        var marker = TeamStatusNavigationModel.Build("CART", 0f, 0f, 0f, 20f, 0f, 1f);

        Assert.True(marker.HasTarget);
        Assert.Equal("CART", marker.Label);
        Assert.Equal(20, marker.DistanceMeters);
        Assert.Equal(0f, marker.RelativeAngleDegrees);
        Assert.Equal("N", marker.CardinalDirection);
        Assert.Equal("^", marker.ArrowText);
    }

    [Fact]
    public void BuildReportsRightBearingRelativeToPlayerForward()
    {
        var marker = TeamStatusNavigationModel.Build("EXTRACT", 0f, 0f, 20f, 0f, 0f, 1f);

        Assert.True(marker.HasTarget);
        Assert.Equal(20, marker.DistanceMeters);
        Assert.Equal(90f, marker.RelativeAngleDegrees);
        Assert.Equal("E", marker.CardinalDirection);
        Assert.Equal(">", marker.ArrowText);
    }

    [Fact]
    public void BuildReturnsMissingMarkerWhenTargetIsUnknown()
    {
        var marker = TeamStatusNavigationModel.Missing("CART");

        Assert.False(marker.HasTarget);
        Assert.Equal("CART", marker.Label);
        Assert.Equal("?", marker.ArrowText);
    }
}
