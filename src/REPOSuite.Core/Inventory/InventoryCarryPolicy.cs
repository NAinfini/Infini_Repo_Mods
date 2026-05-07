using System;

namespace REPOSuite.Core.Inventory;

public sealed class InventoryCarryPolicy
{
    public InventoryCarryPolicy(bool isEnabled, int configuredSlots, bool allowHeadInventory)
    {
        IsEnabled = isEnabled;
        ConfiguredSlots = Math.Max(0, configuredSlots);
        AllowHeadInventory = allowHeadInventory;
    }

    public bool IsEnabled { get; }

    public int ConfiguredSlots { get; }

    public bool AllowHeadInventory { get; }

    public int ResolveSlotCount(int originalSlots)
    {
        if (!IsEnabled || ConfiguredSlots <= 0)
        {
            return Math.Max(0, originalSlots);
        }

        return ConfiguredSlots;
    }

    public bool CanStoreDeathHead()
    {
        return IsEnabled && AllowHeadInventory;
    }

    public string CreateReport(int originalSlots)
    {
        return $"enabled={IsEnabled}, slots={ResolveSlotCount(originalSlots)}, headInventory={CanStoreDeathHead()}";
    }
}
