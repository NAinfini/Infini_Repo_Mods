using System;
using System.Globalization;

namespace REPOSuite.Core.Ping;

public sealed class WorldPingPresentation
{
    private WorldPingPresentation(string typeText, string ownerText, string distanceText, float alpha)
    {
        TypeText = typeText;
        OwnerText = ownerText;
        DistanceText = distanceText;
        Alpha = alpha;
    }

    public string TypeText { get; }

    public string OwnerText { get; }

    public string DistanceText { get; }

    public float Alpha { get; }

    public string LabelText => string.Concat(TypeText, " - ", OwnerText, " - ", DistanceText);

    public static WorldPingPresentation Build(
        string? pingType,
        string? ownerName,
        float distanceMeters,
        float secondsRemaining,
        float totalDurationSeconds)
    {
        var type = string.IsNullOrWhiteSpace(pingType) ? "PING" : pingType!.Trim().ToUpperInvariant();
        var owner = string.IsNullOrWhiteSpace(ownerName) ? "local" : ownerName!.Trim();
        var distance = Math.Max(0, (int)Math.Round(Math.Max(0f, distanceMeters)));
        var duration = Math.Max(0.1f, totalDurationSeconds);
        var remaining = Math.Max(0f, secondsRemaining);
        var alpha = Math.Min(1f, Math.Max(0.25f, remaining / Math.Min(1.5f, duration)));

        return new WorldPingPresentation(
            type,
            owner,
            string.Concat(distance.ToString(CultureInfo.InvariantCulture), "m"),
            alpha);
    }
}
