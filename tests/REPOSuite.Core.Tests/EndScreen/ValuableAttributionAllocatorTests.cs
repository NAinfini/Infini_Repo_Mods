using REPOSuite.Core.EndScreen;

namespace REPOSuite.Core.Tests.EndScreen;

public sealed class ValuableAttributionAllocatorTests
{
    [Fact]
    public void AllocateByWeightsSplitsValueByContribution()
    {
        var shares = ValuableAttributionAllocator.AllocateByWeights(new Dictionary<string, float>
        {
            ["alice"] = 3,
            ["bob"] = 1
        }, totalValue: 100);

        Assert.Equal(75, shares.Single(share => share.PlayerId == "alice").Value);
        Assert.Equal(25, shares.Single(share => share.PlayerId == "bob").Value);
    }

    [Fact]
    public void AllocateByWeightsPreservesTotalWhenRounding()
    {
        var shares = ValuableAttributionAllocator.AllocateByWeights(new Dictionary<string, float>
        {
            ["alice"] = 1,
            ["bob"] = 1,
            ["cora"] = 1
        }, totalValue: 100);

        Assert.Equal(100, shares.Sum(share => share.Value));
    }

    [Fact]
    public void AllocateByWeightsReturnsNoSharesWithoutPositiveWeights()
    {
        var shares = ValuableAttributionAllocator.AllocateByWeights(new Dictionary<string, float>
        {
            ["alice"] = 0,
            ["bob"] = -1
        }, totalValue: 100);

        Assert.Empty(shares);
    }
}
