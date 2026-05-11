using REPOSuite.Core.Ping;
using Xunit;

namespace REPOSuite.Core.Tests.Ping;

public sealed class WorldPingPresentationTests
{
    [Fact]
    public void BuildFormatsTypeOwnerAndDistance()
    {
        var presentation = WorldPingPresentation.Build(
            pingType: "cart",
            ownerName: "NA infini",
            distanceMeters: 18.4f,
            secondsRemaining: 4.5f,
            totalDurationSeconds: 6f);

        Assert.Equal("CART", presentation.TypeText);
        Assert.Equal("NA infini", presentation.OwnerText);
        Assert.Equal("18m", presentation.DistanceText);
        Assert.Equal("CART - NA infini - 18m", presentation.LabelText);
    }

    [Fact]
    public void BuildClampsFadeAlphaNearExpiration()
    {
        var presentation = WorldPingPresentation.Build(
            pingType: "danger",
            ownerName: "",
            distanceMeters: 8f,
            secondsRemaining: 0.3f,
            totalDurationSeconds: 6f);

        Assert.Equal("DANGER", presentation.TypeText);
        Assert.Equal("8m", presentation.DistanceText);
        Assert.InRange(presentation.Alpha, 0.2f, 0.6f);
    }

    [Fact]
    public void BuildUsesLocalOwnerWhenNameIsMissing()
    {
        var presentation = WorldPingPresentation.Build(
            pingType: "",
            ownerName: "",
            distanceMeters: -10f,
            secondsRemaining: 6f,
            totalDurationSeconds: 6f);

        Assert.Equal("PING", presentation.TypeText);
        Assert.Equal("local", presentation.OwnerText);
        Assert.Equal("0m", presentation.DistanceText);
        Assert.Equal(1f, presentation.Alpha);
    }
}
