using System;

namespace REPOSuite.Core.Ping;

public sealed class WorldPingMarkerState
{
    public WorldPingMarkerState(float fixedX, float fixedY, float fixedZ, int followViewId, float offsetY)
    {
        FixedX = fixedX;
        FixedY = fixedY;
        FixedZ = fixedZ;
        FollowViewId = followViewId;
        OffsetY = offsetY;
    }

    public float FixedX { get; }

    public float FixedY { get; }

    public float FixedZ { get; }

    public int FollowViewId { get; }

    public float OffsetY { get; }

    public (float X, float Y, float Z) ResolvePosition(Func<int, (float X, float Y, float Z)?> resolveFollowPosition)
    {
        if (FollowViewId > 0)
        {
            var followed = resolveFollowPosition(FollowViewId);
            if (followed.HasValue)
            {
                return (followed.Value.X, followed.Value.Y + OffsetY, followed.Value.Z);
            }
        }

        return (FixedX, FixedY, FixedZ);
    }
}
