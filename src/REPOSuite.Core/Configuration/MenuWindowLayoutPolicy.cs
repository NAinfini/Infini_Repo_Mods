using System;

namespace REPOSuite.Core.Configuration;

public static class MenuWindowLayoutPolicy
{
    private const float Margin = 20f;
    private const float MinWidth = 420f;
    private const float MinHeight = 320f;

    public static MenuWindowLayout Clamp(float x, float y, float width, float height, float screenWidth, float screenHeight)
    {
        var maxWidth = Math.Max(MinWidth, screenWidth - (Margin * 2f));
        var maxHeight = Math.Max(MinHeight, screenHeight - (Margin * 2f));
        var clampedWidth = ClampValue(width, MinWidth, maxWidth);
        var clampedHeight = ClampValue(height, MinHeight, maxHeight);

        return new MenuWindowLayout(
            ClampValue(x, Margin, Math.Max(Margin, screenWidth - clampedWidth - Margin)),
            ClampValue(y, Margin, Math.Max(Margin, screenHeight - clampedHeight - Margin)),
            clampedWidth,
            clampedHeight);
    }

    private static float ClampValue(float value, float min, float max)
    {
        if (value < min)
        {
            return min;
        }

        return value > max ? max : value;
    }
}
