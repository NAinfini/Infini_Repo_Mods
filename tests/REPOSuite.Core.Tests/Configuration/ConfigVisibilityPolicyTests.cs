using REPOSuite.Core.Configuration;

namespace REPOSuite.Core.Tests.Configuration;

public sealed class ConfigVisibilityPolicyTests
{
    [Theory]
    [InlineData("HideFromInfiniConfig")]
    [InlineData("HideREPOConfig")]
    [InlineData("HideFromREPOConfig")]
    public void IsHidden_RecognizesInfiniAndRepoConfigTags(string tag)
    {
        Assert.True(ConfigVisibilityPolicy.IsHidden(new object?[] { tag }));
    }

    [Fact]
    public void IsHidden_IgnoresUnrelatedOrMissingTags()
    {
        Assert.False(ConfigVisibilityPolicy.IsHidden(null));
        Assert.False(ConfigVisibilityPolicy.IsHidden(new object?[] { "OtherTag", null }));
    }
}
