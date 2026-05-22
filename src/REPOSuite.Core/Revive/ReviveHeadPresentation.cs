namespace REPOSuite.Core.Revive;

public enum ReviveHeadPresentationState
{
    Disabled,
    Waiting,
    Ready,
    Blocked,
    Done
}

public sealed class ReviveHeadPresentation
{
    private ReviveHeadPresentation(
        ReviveHeadPresentationState state,
        bool isReady,
        bool isVisible,
        string stateText,
        string zoneText,
        string detailText)
    {
        State = state;
        IsReady = isReady;
        IsVisible = isVisible;
        StateText = stateText;
        ZoneText = zoneText;
        DetailText = detailText;
    }

    public ReviveHeadPresentationState State { get; }

    public bool IsReady { get; }

    public bool IsVisible { get; }

    public string StateText { get; }

    public string ZoneText { get; }

    public string DetailText { get; }

    public static ReviveHeadPresentation Build(
        bool isEnabled,
        bool reviveInTruck,
        bool reviveInExtraction,
        bool isInTruck,
        bool isInExtraction,
        bool hasRevived)
    {
        return Build(
            isEnabled,
            reviveInTruck,
            reviveInExtraction,
            isInTruck,
            isInExtraction,
            hasRevived,
            isInCart: false);
    }

    public static ReviveHeadPresentation Build(
        bool isEnabled,
        bool reviveInTruck,
        bool reviveInExtraction,
        bool isInTruck,
        bool isInExtraction,
        bool hasRevived,
        bool isInCart)
    {
        var zoneText = BuildZoneText(reviveInTruck, reviveInExtraction);
        if (!isEnabled || (!reviveInTruck && !reviveInExtraction))
        {
            return new ReviveHeadPresentation(
                ReviveHeadPresentationState.Disabled,
                isReady: false,
                isVisible: false,
                stateText: "DISABLED",
                zoneText: zoneText,
                detailText: "No revive zone is currently enabled");
        }

        if (hasRevived)
        {
            return new ReviveHeadPresentation(
                ReviveHeadPresentationState.Done,
                isReady: false,
                isVisible: true,
                stateText: "REVIVED",
                zoneText: zoneText,
                detailText: "Revive trigger already completed");
        }

        if (isInCart)
        {
            return new ReviveHeadPresentation(
                ReviveHeadPresentationState.Blocked,
                isReady: false,
                isVisible: true,
                stateText: "REVIVE BLOCKED",
                zoneText: zoneText,
                detailText: "Remove head from cart");
        }

        var ready = (reviveInTruck && isInTruck) || (reviveInExtraction && isInExtraction);
        if (ready)
        {
            return new ReviveHeadPresentation(
                ReviveHeadPresentationState.Ready,
                isReady: true,
                isVisible: true,
                stateText: "REVIVE READY",
                zoneText: BuildActiveZoneText(reviveInTruck, reviveInExtraction, isInTruck, isInExtraction),
                detailText: "Release the head in the revive zone");
        }

        return new ReviveHeadPresentation(
            ReviveHeadPresentationState.Waiting,
            isReady: false,
            isVisible: true,
            stateText: BuildCarryText(reviveInTruck, reviveInExtraction),
            zoneText: zoneText,
            detailText: "Configured revive zone is not reached yet");
    }

    private static string BuildZoneText(bool reviveInTruck, bool reviveInExtraction)
    {
        if (reviveInTruck && reviveInExtraction)
        {
            return "Truck or Extraction";
        }

        if (reviveInTruck)
        {
            return "Truck";
        }

        return reviveInExtraction ? "Extraction" : "No active revive zone";
    }

    private static string BuildActiveZoneText(bool reviveInTruck, bool reviveInExtraction, bool isInTruck, bool isInExtraction)
    {
        if (reviveInTruck && isInTruck && reviveInExtraction && isInExtraction)
        {
            return "Truck or Extraction";
        }

        if (reviveInTruck && isInTruck)
        {
            return "Truck";
        }

        return reviveInExtraction && isInExtraction ? "Extraction" : BuildZoneText(reviveInTruck, reviveInExtraction);
    }

    private static string BuildCarryText(bool reviveInTruck, bool reviveInExtraction)
    {
        if (reviveInTruck && reviveInExtraction)
        {
            return "CARRY TO REVIVE ZONE";
        }

        if (reviveInTruck)
        {
            return "CARRY TO TRUCK";
        }

        return "CARRY TO EXTRACTION";
    }
}
