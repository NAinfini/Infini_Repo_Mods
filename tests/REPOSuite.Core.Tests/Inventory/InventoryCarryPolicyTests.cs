using REPOSuite.Core.Inventory;
using Xunit;

namespace REPOSuite.Core.Tests.Inventory;

public sealed class InventoryCarryPolicyTests
{
    [Fact]
    public void ResolveSlotCountReturnsOriginalWhenDisabled()
    {
        var policy = new InventoryCarryPolicy(isEnabled: false, configuredSlots: 8, allowHeadInventory: true);

        Assert.Equal(3, policy.ResolveSlotCount(originalSlots: 3));
    }

    [Fact]
    public void ResolveSlotCountUsesConfiguredSlotsWhenEnabled()
    {
        var policy = new InventoryCarryPolicy(isEnabled: true, configuredSlots: 8, allowHeadInventory: true);

        Assert.Equal(8, policy.ResolveSlotCount(originalSlots: 3));
    }

    [Fact]
    public void CanStoreHeadRequiresExplicitToggle()
    {
        var policy = new InventoryCarryPolicy(isEnabled: true, configuredSlots: 8, allowHeadInventory: false);

        Assert.False(policy.CanStoreDeathHead());
    }
}
