using REPOSuite.Core.ShrinkCart;
using Xunit;

namespace REPOSuite.Core.Tests.ShrinkCart;

public sealed class ShrinkCartPolicyTests
{
    [Fact]
    public void EvaluateReturnsOriginalScaleWhenDisabled()
    {
        var policy = new ShrinkCartPolicy(
            isEnabled: false,
            onlyValuables: true,
            targetScaleMultiplier: 0.5f,
            minimumScaleMultiplier: 0.25f,
            scaleSpeedPerSecond: 2f,
            adjustMass: true,
            massMultiplier: 0.5f,
            cartGuardEnabled: true);

        var result = policy.Evaluate(
            isInCart: true,
            isValuable: true,
            currentScaleMultiplier: 1f,
            deltaTimeSeconds: 1f);

        Assert.Equal(1f, result.ScaleMultiplier);
        Assert.False(result.ShouldAdjustMass);
    }

    [Fact]
    public void EvaluateShrinksValuableTowardClampedTarget()
    {
        var policy = new ShrinkCartPolicy(
            isEnabled: true,
            onlyValuables: true,
            targetScaleMultiplier: 0.1f,
            minimumScaleMultiplier: 0.4f,
            scaleSpeedPerSecond: 0.25f,
            adjustMass: true,
            massMultiplier: 0.25f,
            cartGuardEnabled: true);

        var result = policy.Evaluate(
            isInCart: true,
            isValuable: true,
            currentScaleMultiplier: 1f,
            deltaTimeSeconds: 1f);

        Assert.Equal(0.75f, result.ScaleMultiplier);
        Assert.True(result.ShouldAdjustMass);
        Assert.Equal(0.25f, result.MassMultiplier);
    }

    [Fact]
    public void EvaluateRestoresObjectOutsideCart()
    {
        var policy = new ShrinkCartPolicy(
            isEnabled: true,
            onlyValuables: true,
            targetScaleMultiplier: 0.5f,
            minimumScaleMultiplier: 0.25f,
            scaleSpeedPerSecond: 0.25f,
            adjustMass: true,
            massMultiplier: 0.5f,
            cartGuardEnabled: true);

        var result = policy.Evaluate(
            isInCart: false,
            isValuable: true,
            currentScaleMultiplier: 0.5f,
            deltaTimeSeconds: 1f);

        Assert.Equal(0.75f, result.ScaleMultiplier);
        Assert.False(result.ShouldAdjustMass);
    }

    [Theory]
    [InlineData(true, "enemy rig")]
    [InlineData(false, "C.A.R.T. Cannon")]
    [InlineData(false, "C.A.R.T. Laser")]
    public void EvaluateDoesNotShrinkUnsafeCartObjects(bool isEnemy, string itemName)
    {
        var policy = new ShrinkCartPolicy(
            isEnabled: true,
            onlyValuables: false,
            targetScaleMultiplier: 0.5f,
            minimumScaleMultiplier: 0.25f,
            scaleSpeedPerSecond: 1f,
            adjustMass: true,
            massMultiplier: 0.5f,
            cartGuardEnabled: true);

        var result = policy.Evaluate(
            isInCart: true,
            isValuable: false,
            isEnemy: isEnemy,
            itemName: itemName,
            currentScaleMultiplier: 0.5f,
            deltaTimeSeconds: 1f);

        Assert.Equal(1f, result.ScaleMultiplier);
        Assert.False(result.ShouldAdjustMass);
    }

    [Fact]
    public void ShouldBlockValueLossOnlyBlocksValuablesInCartWhenGuardEnabled()
    {
        var policy = new ShrinkCartPolicy(
            isEnabled: true,
            onlyValuables: true,
            targetScaleMultiplier: 0.5f,
            minimumScaleMultiplier: 0.25f,
            scaleSpeedPerSecond: 1f,
            adjustMass: false,
            massMultiplier: 1f,
            cartGuardEnabled: true);

        Assert.True(policy.ShouldBlockValueLoss(isInCart: true, isValuable: true));
        Assert.False(policy.ShouldBlockValueLoss(isInCart: false, isValuable: true));
        Assert.False(policy.ShouldBlockValueLoss(isInCart: true, isValuable: false));
    }
}
