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

    [Fact]
    public void CreateReportShowsResolvedRuntimePolicy()
    {
        var disabled = new InventoryCarryPolicy(isEnabled: false, configuredSlots: 8, allowHeadInventory: true);
        var enabled = new InventoryCarryPolicy(isEnabled: true, configuredSlots: 8, allowHeadInventory: true);

        Assert.Equal("enabled=False, slots=3, headInventory=False", disabled.CreateReport(originalSlots: 3));
        Assert.Equal("enabled=True, slots=8, headInventory=True", enabled.CreateReport(originalSlots: 3));
    }
}
