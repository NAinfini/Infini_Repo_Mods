using System;

namespace REPOSuite.Core.TeamStatusHud;

public sealed class TeamStatusNavigationModel
{
    private TeamStatusNavigationModel(
        string label,
        bool hasTarget,
        int distanceMeters,
        float relativeAngleDegrees,
        string cardinalDirection,
        string arrowText)
    {
        Label = string.IsNullOrWhiteSpace(label) ? "TARGET" : label.Trim();
        HasTarget = hasTarget;
        DistanceMeters = Math.Max(0, distanceMeters);
        RelativeAngleDegrees = NormalizeSignedAngle(relativeAngleDegrees);
        CardinalDirection = string.IsNullOrWhiteSpace(cardinalDirection) ? "?" : cardinalDirection;
        ArrowText = string.IsNullOrWhiteSpace(arrowText) ? "?" : arrowText;
    }

    public string Label { get; }

    public bool HasTarget { get; }

    public int DistanceMeters { get; }

    public float RelativeAngleDegrees { get; }

    public string CardinalDirection { get; }

    public string ArrowText { get; }

    public string DistanceText => HasTarget ? $"{DistanceMeters}m" : "--";

    public static TeamStatusNavigationModel Missing(string label)
    {
        return new TeamStatusNavigationModel(label, false, 0, 0f, "?", "?");
    }

    public static TeamStatusNavigationModel Build(
        string label,
        float playerX,
        float playerZ,
        float targetX,
        float targetZ,
        float forwardX,
        float forwardZ)
    {
        var toTargetX = targetX - playerX;
        var toTargetZ = targetZ - playerZ;
        var distance = Math.Sqrt((toTargetX * toTargetX) + (toTargetZ * toTargetZ));
        if (distance < 0.01d)
        {
            return new TeamStatusNavigationModel(label, true, 0, 0f, "N", "^");
        }

        var forwardLength = Math.Sqrt((forwardX * forwardX) + (forwardZ * forwardZ));
        if (forwardLength < 0.01d)
        {
            forwardX = 0f;
            forwardZ = 1f;
            forwardLength = 1d;
        }

        var normalizedForwardX = forwardX / forwardLength;
        var normalizedForwardZ = forwardZ / forwardLength;
        var normalizedTargetX = toTargetX / distance;
        var normalizedTargetZ = toTargetZ / distance;
        var cross = (normalizedForwardZ * normalizedTargetX) - (normalizedForwardX * normalizedTargetZ);
        var dot = (normalizedForwardX * normalizedTargetX) + (normalizedForwardZ * normalizedTargetZ);
        var relativeAngle = (float)(Math.Atan2(cross, dot) * (180d / Math.PI));
        var worldAngle = (float)(Math.Atan2(normalizedTargetX, normalizedTargetZ) * (180d / Math.PI));

        return new TeamStatusNavigationModel(
            label,
            true,
            (int)Math.Round(distance),
            relativeAngle,
            CardinalFromWorldAngle(worldAngle),
            ArrowFromRelativeAngle(relativeAngle));
    }

    private static string ArrowFromRelativeAngle(float angle)
    {
        var normalized = NormalizeSignedAngle(angle);
        if (normalized >= -22.5f && normalized <= 22.5f)
        {
            return "^";
        }

        if (normalized > 22.5f && normalized < 157.5f)
        {
            return ">";
        }

        if (normalized < -22.5f && normalized > -157.5f)
        {
            return "<";
        }

        return "v";
    }

    private static string CardinalFromWorldAngle(float angle)
    {
        var normalized = angle % 360f;
        if (normalized < 0f)
        {
            normalized += 360f;
        }

        var index = (int)Math.Floor(((normalized + 22.5f) % 360f) / 45f);
        var directions = new[] { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };
        return directions[index];
    }

    private static float NormalizeSignedAngle(float angle)
    {
        var normalized = angle % 360f;
        if (normalized > 180f)
        {
            normalized -= 360f;
        }
        else if (normalized < -180f)
        {
            normalized += 360f;
        }

        return normalized;
    }
}
