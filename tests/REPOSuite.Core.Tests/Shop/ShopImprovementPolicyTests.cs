using REPOSuite.Core.Shop;
using Xunit;

namespace REPOSuite.Core.Tests.Shop;

public sealed class ShopImprovementPolicyTests
{
    [Fact]
    public void ApplyStockOverrideReturnsOriginalWhenDisabled()
    {
        var policy = new ShopImprovementPolicy(isEnabled: false, stockOverride: 12, priceMultiplier: 2);

        Assert.Equal(4, policy.ApplyStockOverride(4));
    }

    [Fact]
    public void ApplyStockOverrideUsesConfiguredValueWhenEnabled()
    {
        var policy = new ShopImprovementPolicy(isEnabled: true, stockOverride: 12, priceMultiplier: 2);

        Assert.Equal(12, policy.ApplyStockOverride(4));
    }

    [Fact]
    public void ApplyPriceMultiplierRoundsUp()
    {
        var policy = new ShopImprovementPolicy(isEnabled: true, stockOverride: 0, priceMultiplier: 1.25f);

        Assert.Equal(13, policy.ApplyPriceMultiplier(10));
    }

    [Fact]
    public void PurchaseHistoryCountsItemsByName()
    {
        var history = new ShopPurchaseHistory();

        history.RecordAdded("Health Pack");
        history.RecordAdded("Health Pack");
        history.RecordRemoved("Health Pack");

        Assert.Equal(1, history.GetCount("Health Pack"));
    }

    [Fact]
    public void PurchaseHistorySnapshotNormalizesAndSortsItems()
    {
        var history = new ShopPurchaseHistory();

        history.RecordAdded("  Upgrade B  ");
        history.RecordAdded("Health Pack");
        history.RecordAdded("Health Pack");

        var snapshot = history.CreateSnapshot();

        Assert.Collection(
            snapshot,
            entry =>
            {
                Assert.Equal("Health Pack", entry.ItemName);
                Assert.Equal(2, entry.Count);
            },
            entry =>
            {
                Assert.Equal("Upgrade B", entry.ItemName);
                Assert.Equal(1, entry.Count);
            });
        Assert.Equal("Health Pack:2, Upgrade B:1", history.CreateSummary());
    }

    [Fact]
    public void PurchaseHistoryCanRoundTripSerializedSnapshots()
    {
        var history = new ShopPurchaseHistory();
        history.RecordAdded("Health Pack");
        history.RecordAdded("Upgrade B");
        history.RecordAdded("Health Pack");

        var serialized = history.SerializeSnapshot();

        var restored = new ShopPurchaseHistory();
        restored.MergeSerializedSnapshot(serialized);

        Assert.Equal("Health Pack:2, Upgrade B:1", restored.CreateSummary());
    }

    [Fact]
    public void PurchaseHistoryCanRoundTripSerializedSnapshotsWithDelimitersInItemNames()
    {
        var history = new ShopPurchaseHistory();
        history.RecordAdded("Upgrade: A|B");
        history.RecordAdded("Upgrade: A|B");

        var serialized = history.SerializeSnapshot();

        var restored = new ShopPurchaseHistory();
        restored.MergeSerializedSnapshot(serialized);

        Assert.Equal(2, restored.GetCount("Upgrade: A|B"));
    }

    [Fact]
    public void PurchaseHistoryMergeUsesHighestKnownCount()
    {
        var history = new ShopPurchaseHistory();
        history.RecordAdded("Health Pack");

        history.MergeSerializedSnapshot("Health Pack:3|Upgrade B:1");

        Assert.Equal("Health Pack:3, Upgrade B:1", history.CreateSummary());
    }

    [Fact]
    public void PurchaseHistoryCreatesPremiumSummary()
    {
        var history = new ShopPurchaseHistory();
        history.RecordAdded("Health Pack");
        history.RecordAdded("Upgrade B");
        history.RecordAdded("Health Pack");

        var summary = history.CreatePremiumSummary(maxItems: 2);

        Assert.Equal(3, summary.TotalPurchases);
        Assert.Equal("3 team picks", summary.TotalPurchasesText);
        Assert.Equal("Health Pack x2, Upgrade B x1", summary.CompactText);
    }
}
