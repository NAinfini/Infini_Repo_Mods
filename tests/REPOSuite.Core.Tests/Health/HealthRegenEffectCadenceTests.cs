using REPOSuite.Core.Health;
using Xunit;

namespace REPOSuite.Core.Tests.Health;

public sealed class HealthRegenEffectCadenceTests
{
    [Fact]
    public void ShouldPlayEffectWhenAccumulatedHealReachesThreshold()
    {
        var cadence = new HealthRegenEffectCadence(
            minHealForEffect: 5,
            maxSecondsBetweenEffects: 2,
            accumulatedHealSinceEffect: 4,
            secondsSinceEffect: 0.5f);

        var result = cadence.Tick(healAmount: 1, deltaTimeSeconds: 0.1f);

        Assert.True(result.ShouldPlayEffect);
        Assert.Equal(0, result.AccumulatedHealSinceEffect);
        Assert.Equal(0, result.SecondsSinceEffect);
    }

    [Fact]
    public void ShouldPlayEffectWhenMaxSecondsElapsedWithAnyHeal()
    {
        var cadence = new HealthRegenEffectCadence(
            minHealForEffect: 10,
            maxSecondsBetweenEffects: 1,
            accumulatedHealSinceEffect: 2,
            secondsSinceEffect: 0.95f);

        var result = cadence.Tick(healAmount: 1, deltaTimeSeconds: 0.1f);

        Assert.True(result.ShouldPlayEffect);
        Assert.Equal(0, result.AccumulatedHealSinceEffect);
        Assert.Equal(0, result.SecondsSinceEffect);
    }

    [Fact]
    public void ShouldAccumulateWithoutEffectBelowThresholds()
    {
        var cadence = new HealthRegenEffectCadence(
            minHealForEffect: 5,
            maxSecondsBetweenEffects: 2,
            accumulatedHealSinceEffect: 1,
            secondsSinceEffect: 0.5f);

        var result = cadence.Tick(healAmount: 1, deltaTimeSeconds: 0.25f);

        Assert.False(result.ShouldPlayEffect);
        Assert.Equal(2, result.AccumulatedHealSinceEffect);
        Assert.Equal(0.75f, result.SecondsSinceEffect);
    }

    [Fact]
    public void ShouldNotAdvanceCadenceWhenNoHealApplied()
    {
        var cadence = new HealthRegenEffectCadence(
            minHealForEffect: 5,
            maxSecondsBetweenEffects: 2,
            accumulatedHealSinceEffect: 3,
            secondsSinceEffect: 1);

        var result = cadence.Tick(healAmount: 0, deltaTimeSeconds: 0.5f);

        Assert.False(result.ShouldPlayEffect);
        Assert.Equal(3, result.AccumulatedHealSinceEffect);
        Assert.Equal(1, result.SecondsSinceEffect);
    }
}
