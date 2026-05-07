using REPOSuite.Core.Flashlight;
using Xunit;

namespace REPOSuite.Core.Tests.Flashlight;

public sealed class FlashlightQolPolicyTests
{
    [Fact]
    public void ApplyReturnsOriginalValuesWhenDisabled()
    {
        var policy = new FlashlightQolPolicy(isEnabled: false, intensityMultiplier: 2, rangeMultiplier: 3);

        var result = policy.Apply(baseIntensity: 4, baseRange: 10);

        Assert.Equal(4, result.Intensity);
        Assert.Equal(10, result.Range);
    }

    [Fact]
    public void ApplyScalesIntensityAndRange()
    {
        var policy = new FlashlightQolPolicy(isEnabled: true, intensityMultiplier: 2, rangeMultiplier: 1.5f);

        var result = policy.Apply(baseIntensity: 4, baseRange: 10);

        Assert.Equal(8, result.Intensity);
        Assert.Equal(15, result.Range);
    }

    [Fact]
    public void ApplyClampsNegativeMultipliersToZero()
    {
        var policy = new FlashlightQolPolicy(isEnabled: true, intensityMultiplier: -1, rangeMultiplier: -2);

        var result = policy.Apply(baseIntensity: 4, baseRange: 10);

        Assert.Equal(0, result.Intensity);
        Assert.Equal(0, result.Range);
    }
}
