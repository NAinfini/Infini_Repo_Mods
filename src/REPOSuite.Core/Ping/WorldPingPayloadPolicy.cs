using System;

namespace REPOSuite.Core.Ping;

public static class WorldPingPayloadPolicy
{
    public static WorldPingPayload? TryCreate(object[]? data, float maxDurationSeconds, float maxCoordinateMagnitude)
    {
        if (data is null || data.Length < 6 ||
            !TryGetFloat(data[0], out var x) ||
            !TryGetFloat(data[1], out var y) ||
            !TryGetFloat(data[2], out var z) ||
            !TryGetFloat(data[3], out var duration))
        {
            return null;
        }

        var maxCoordinate = Math.Max(0, maxCoordinateMagnitude);
        if (Math.Abs(x) > maxCoordinate || Math.Abs(y) > maxCoordinate || Math.Abs(z) > maxCoordinate)
        {
            return null;
        }

        var ownerName = Truncate(data[4] as string, 12, "remote");
        var pingType = Truncate((data[5] as string)?.ToUpperInvariant(), 12, "PING");
        var followViewId = data.Length > 6 && data[6] is int viewId && viewId > 0 ? viewId : 0;
        var offsetY = data.Length > 7 && TryGetFloat(data[7], out var yOffset) ? Math.Max(0, yOffset) : 0;
        var clampedDuration = Math.Min(Math.Max(0.1f, duration), Math.Max(0.1f, maxDurationSeconds));

        return new WorldPingPayload(x, y, z, clampedDuration, ownerName, pingType, followViewId, offsetY);
    }

    private static bool TryGetFloat(object value, out float result)
    {
        if (value is float floatValue && !float.IsNaN(floatValue) && !float.IsInfinity(floatValue))
        {
            result = floatValue;
            return true;
        }

        result = 0;
        return false;
    }

    private static string Truncate(string? value, int maxLength, string fallback)
    {
        var text = value?.Trim();
        if (string.IsNullOrEmpty(text))
        {
            text = fallback;
        }

        text ??= string.Empty;
        return text.Length <= maxLength ? text : text.Substring(0, maxLength);
    }
}
