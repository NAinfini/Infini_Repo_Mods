using REPOSuite.Core.Ping;

namespace REPOSuite.Core.Tests.Ping;

public sealed class PingWheelSelectionTests
{
    [Fact]
    public void GetSelectedIndexReturnsNullInsideDeadZone()
    {
        Assert.Null(PingWheelSelection.GetSelectedIndex(deltaX: 1, deltaY: 1, deadZoneRadius: 30, optionCount: 4));
    }

    [Fact]
    public void GetSelectedIndexMapsCardinalDirectionsClockwiseFromRight()
    {
        Assert.Equal(0, PingWheelSelection.GetSelectedIndex(deltaX: 100, deltaY: 0, deadZoneRadius: 30, optionCount: 4));
        Assert.Equal(1, PingWheelSelection.GetSelectedIndex(deltaX: 0, deltaY: 100, deadZoneRadius: 30, optionCount: 4));
        Assert.Equal(2, PingWheelSelection.GetSelectedIndex(deltaX: -100, deltaY: 0, deadZoneRadius: 30, optionCount: 4));
        Assert.Equal(3, PingWheelSelection.GetSelectedIndex(deltaX: 0, deltaY: -100, deadZoneRadius: 30, optionCount: 4));
    }

    [Fact]
    public void GetSelectedIndexSupportsEightOptions()
    {
        Assert.Equal(1, PingWheelSelection.GetSelectedIndex(deltaX: 100, deltaY: 100, deadZoneRadius: 30, optionCount: 8));
        Assert.Equal(5, PingWheelSelection.GetSelectedIndex(deltaX: -100, deltaY: -100, deadZoneRadius: 30, optionCount: 8));
    }

    [Fact]
    public void ResolveReleaseSelectionCancelsWhenWheelOpenAndPointerInsideDeadZone()
    {
        var selection = PingWheelSelection.ResolveReleaseSelection(
            wheelVisible: true,
            selectedIndex: null,
            quickPingIndex: 0);

        Assert.Null(selection);
    }

    [Fact]
    public void ResolveReleaseSelectionUsesQuickPingWhenWheelWasNotOpened()
    {
        var selection = PingWheelSelection.ResolveReleaseSelection(
            wheelVisible: false,
            selectedIndex: null,
            quickPingIndex: 0);

        Assert.Equal(0, selection);
    }

    [Fact]
    public void ResolveReleaseSelectionUsesSelectedWheelIndex()
    {
        var selection = PingWheelSelection.ResolveReleaseSelection(
            wheelVisible: true,
            selectedIndex: 3,
            quickPingIndex: 0);

        Assert.Equal(3, selection);
    }
}
