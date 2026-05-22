namespace REPOSuite.Core.Revive;

public sealed class ReviveHeadPolicy
{
    public ReviveHeadPolicy(bool isEnabled, bool reviveInTruck, bool reviveInExtraction)
    {
        IsEnabled = isEnabled;
        ReviveInTruck = reviveInTruck;
        ReviveInExtraction = reviveInExtraction;
    }

    public bool IsEnabled { get; }

    public bool ReviveInTruck { get; }

    public bool ReviveInExtraction { get; }

    public bool ShouldRevive(bool isInTruck, bool isInExtraction, bool hasRevived)
    {
        return ShouldRevive(isInTruck, isInExtraction, hasRevived, isInCart: false);
    }

    public bool ShouldRevive(bool isInTruck, bool isInExtraction, bool hasRevived, bool isInCart)
    {
        if (!IsEnabled || hasRevived)
        {
            return false;
        }

        if (isInCart)
        {
            return false;
        }

        return (ReviveInTruck && isInTruck) || (ReviveInExtraction && isInExtraction);
    }
}
