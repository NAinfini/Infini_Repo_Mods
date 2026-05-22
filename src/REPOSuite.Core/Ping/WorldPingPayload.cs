namespace REPOSuite.Core.Ping;

public sealed class WorldPingPayload
{
    public WorldPingPayload(
        float x,
        float y,
        float z,
        float duration,
        string ownerName,
        string pingType,
        int followViewId,
        float offsetY)
    {
        X = x;
        Y = y;
        Z = z;
        Duration = duration;
        OwnerName = ownerName;
        PingType = pingType;
        FollowViewId = followViewId;
        OffsetY = offsetY;
    }

    public float X { get; }

    public float Y { get; }

    public float Z { get; }

    public float Duration { get; }

    public string OwnerName { get; }

    public string PingType { get; }

    public int FollowViewId { get; }

    public float OffsetY { get; }
}
