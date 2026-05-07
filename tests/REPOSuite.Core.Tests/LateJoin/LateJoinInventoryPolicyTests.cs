using REPOSuite.Core.LateJoin;
using Xunit;

namespace REPOSuite.Core.Tests.LateJoin;

public sealed class LateJoinInventoryPolicyTests
{
    [Fact]
    public void ShouldClearInventoryReturnsTrueWhenEmptyInventoryPolicyIsEnabled()
    {
        var policy = new LateJoinInventoryPolicy(clearInventory: true);

        Assert.True(policy.ShouldClearInventory());
    }

    [Fact]
    public void BuildStatusMessageDocumentsEmptyInventoryPolicy()
    {
        var policy = new LateJoinInventoryPolicy(clearInventory: true);

        Assert.Contains("empty inventory", policy.BuildStatusMessage(), System.StringComparison.OrdinalIgnoreCase);
    }
}
