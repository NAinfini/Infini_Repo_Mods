namespace REPOSuite.Core.SafeZones;

public sealed class SafeZoneProtectionPolicy
{
    public SafeZoneProtectionPolicy(bool isEnabled, bool protectTruck, bool protectExtraction)
    {
        IsEnabled = isEnabled;
        ProtectTruck = protectTruck;
        ProtectExtraction = protectExtraction;
    }

    public bool IsEnabled { get; }

    public bool ProtectTruck { get; }

    public bool ProtectExtraction { get; }

    public bool ShouldBlockPlayerDamage(bool isInTruck, bool isInExtraction)
    {
        return IsEnabled &&
            ((ProtectTruck && isInTruck) || (ProtectExtraction && isInExtraction));
    }

    public bool ShouldBlockValuableDamage(bool isValuable, bool isInTruck, bool isInExtraction)
    {
        return isValuable && ShouldBlockPlayerDamage(isInTruck, isInExtraction);
    }
}
