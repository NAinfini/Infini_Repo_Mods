using REPOSuite.Core.Ping;
using Xunit;

namespace REPOSuite.Core.Tests.Ping;

public sealed class WorldPingMarkerStateTests
{
    [Fact]
    public void ResolvePositionUsesFollowPositionWhenAvailable()
    {
        var marker = new WorldPingMarkerState(
            fixedX: 1,
            fixedY: 2,
            fixedZ: 3,
            followViewId: 42,
            offsetY: 0.5f);

        var position = marker.ResolvePosition(viewId => viewId == 42 ? (10f, 20f, 30f) : null);

        Assert.Equal((10f, 20.5f, 30f), position);
    }

    [Fact]
    public void ResolvePositionFallsBackToFixedPositionWhenFollowTargetMissing()
    {
        var marker = new WorldPingMarkerState(
            fixedX: 1,
            fixedY: 2,
            fixedZ: 3,
            followViewId: 42,
            offsetY: 0.5f);

        var position = marker.ResolvePosition(_ => null);

        Assert.Equal((1f, 2f, 3f), position);
    }
}
