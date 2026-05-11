using REPOSuite.Core.Spectator;
using Xunit;

namespace REPOSuite.Core.Tests.Spectator;

public sealed class SpectatorTargetCyclerTests
{
    [Fact]
    public void NextWrapsAroundTargets()
    {
        var cycler = new SpectatorTargetCycler(new[] { "alice", "bob" });

        Assert.Equal("alice", cycler.Current);
        Assert.Equal("bob", cycler.Next());
        Assert.Equal("alice", cycler.Next());
    }

    [Fact]
    public void PreviousWrapsAroundTargets()
    {
        var cycler = new SpectatorTargetCycler(new[] { "alice", "bob" });

        Assert.Equal("bob", cycler.Previous());
    }

    [Fact]
    public void EmptyTargetListReturnsUnknown()
    {
        var cycler = new SpectatorTargetCycler(System.Array.Empty<string>());

        Assert.Equal("unknown", cycler.Current);
    }

    [Fact]
    public void OverlayPresentationFormatsTargetAndControls()
    {
        var overlay = SpectatorOverlayPresentation.Build(
            targetName: " alice [DEAD] ",
            nextKey: "E",
            previousKey: "Q");

        Assert.Equal("SPECTATING", overlay.ModeText);
        Assert.Equal("alice", overlay.TargetText);
        Assert.Equal("Q / E switch target", overlay.ControlsText);
    }

    [Fact]
    public void OverlayPresentationDoesNotDuplicateMatchingControlKeys()
    {
        var overlay = SpectatorOverlayPresentation.Build(
            targetName: "alice",
            nextKey: "E",
            previousKey: " E ");

        Assert.Equal("E switch target", overlay.ControlsText);
    }
}
