namespace REPOSuite.Core.Spectator;

public sealed class SpectatorOverlayPresentation
{
    private SpectatorOverlayPresentation(string targetText, string controlsText)
    {
        TargetText = targetText;
        ControlsText = controlsText;
    }

    public string ModeText => "SPECTATING";

    public string TargetText { get; }

    public string ControlsText { get; }

    public static SpectatorOverlayPresentation Build(string? targetName, string? nextKey, string? previousKey)
    {
        var target = NormalizeTarget(targetName);
        var next = string.IsNullOrWhiteSpace(nextKey) ? "Next" : nextKey!.Trim();
        var previous = string.IsNullOrWhiteSpace(previousKey) ? "Previous" : previousKey!.Trim();
        var controls = string.Equals(previous, next, System.StringComparison.OrdinalIgnoreCase)
            ? string.Concat(next, " switch target")
            : string.Concat(previous, " / ", next, " switch target");
        return new SpectatorOverlayPresentation(target, controls);
    }

    private static string NormalizeTarget(string? targetName)
    {
        if (string.IsNullOrWhiteSpace(targetName))
        {
            return "unknown";
        }

        var target = targetName!.Trim();
        return target.EndsWith("[DEAD]", System.StringComparison.Ordinal)
            ? target.Substring(0, target.Length - "[DEAD]".Length).Trim()
            : target;
    }
}
