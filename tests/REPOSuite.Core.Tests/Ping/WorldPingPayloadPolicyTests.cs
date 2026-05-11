using REPOSuite.Core.Ping;
using Xunit;

namespace REPOSuite.Core.Tests.Ping;

public sealed class WorldPingPayloadPolicyTests
{
    [Fact]
    public void TryCreateAcceptsValidPayload()
    {
        var payload = WorldPingPayloadPolicy.TryCreate(
            new object[] { 1f, 2f, 3f, 6f, "Player", "ITEM", 42, 0.5f },
            maxDurationSeconds: 30f,
            maxCoordinateMagnitude: 1000f);

        Assert.NotNull(payload);
        Assert.Equal("ITEM", payload!.PingType);
        Assert.Equal(42, payload.FollowViewId);
    }

    [Fact]
    public void TryCreateRejectsShortPayload()
    {
        Assert.Null(WorldPingPayloadPolicy.TryCreate(new object[] { 1f, 2f }, 30f, 1000f));
    }

    [Fact]
    public void TryCreateRejectsOversizedCoordinates()
    {
        Assert.Null(WorldPingPayloadPolicy.TryCreate(
            new object[] { 2000f, 2f, 3f, 6f, "Player", "ITEM" },
            maxDurationSeconds: 30f,
            maxCoordinateMagnitude: 1000f));
    }

    [Fact]
    public void TryCreateClampsDurationAndText()
    {
        var payload = WorldPingPayloadPolicy.TryCreate(
            new object[] { 1f, 2f, 3f, 99f, "VeryLongPlayerName", "VeryLongPingType" },
            maxDurationSeconds: 10f,
            maxCoordinateMagnitude: 1000f);

        Assert.NotNull(payload);
        Assert.Equal(10f, payload!.Duration);
        Assert.Equal("VeryLongPlay", payload.OwnerName);
        Assert.Equal("VERYLONGPING", payload.PingType);
    }
}
