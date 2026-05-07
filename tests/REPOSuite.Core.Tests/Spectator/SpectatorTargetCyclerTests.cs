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
}
