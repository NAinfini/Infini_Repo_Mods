using System;

namespace REPOSuite.Core.Ping;

public static class PingWheelSelection
{
    public static int? GetSelectedIndex(float deltaX, float deltaY, float deadZoneRadius, int optionCount)
    {
        if (optionCount <= 0)
        {
            return null;
        }

        var distance = Math.Sqrt((deltaX * deltaX) + (deltaY * deltaY));
        if (distance < Math.Max(0, deadZoneRadius))
        {
            return null;
        }

        var angle = Math.Atan2(deltaY, deltaX) * (180d / Math.PI);
        if (angle < 0)
        {
            angle += 360d;
        }

        var sectionSize = 360d / optionCount;
        var shiftedAngle = (angle + (sectionSize / 2d)) % 360d;
        return (int)Math.Floor(shiftedAngle / sectionSize);
    }

    public static int? ResolveReleaseSelection(bool wheelVisible, int? selectedIndex, int quickPingIndex)
    {
        return wheelVisible ? selectedIndex : Math.Max(0, quickPingIndex);
    }
}
