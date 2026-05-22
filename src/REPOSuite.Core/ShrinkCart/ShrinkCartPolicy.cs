using System;

namespace REPOSuite.Core.ShrinkCart;

public sealed class ShrinkCartPolicy
{
    public ShrinkCartPolicy(
        bool isEnabled,
        bool onlyValuables,
        float targetScaleMultiplier,
        float minimumScaleMultiplier,
        float scaleSpeedPerSecond,
        bool adjustMass,
        float massMultiplier,
        bool cartGuardEnabled)
    {
        IsEnabled = isEnabled;
        OnlyValuables = onlyValuables;
        TargetScaleMultiplier = ClampPositive(targetScaleMultiplier, fallback: 1f);
        MinimumScaleMultiplier = ClampPositive(minimumScaleMultiplier, fallback: 0.25f);
        ScaleSpeedPerSecond = Math.Max(0, scaleSpeedPerSecond);
        AdjustMass = adjustMass;
        MassMultiplier = ClampPositive(massMultiplier, fallback: 1f);
        CartGuardEnabled = cartGuardEnabled;
    }

    public bool IsEnabled { get; }

    public bool OnlyValuables { get; }

    public float TargetScaleMultiplier { get; }

    public float MinimumScaleMultiplier { get; }

    public float ScaleSpeedPerSecond { get; }

    public bool AdjustMass { get; }

    public float MassMultiplier { get; }

    public bool CartGuardEnabled { get; }

    public ShrinkCartEvaluation Evaluate(
        bool isInCart,
        bool isValuable,
        float currentScaleMultiplier,
        float deltaTimeSeconds)
    {
        return Evaluate(
            isInCart,
            isValuable,
            isEnemy: false,
            itemName: string.Empty,
            currentScaleMultiplier,
            deltaTimeSeconds);
    }

    public ShrinkCartEvaluation Evaluate(
        bool isInCart,
        bool isValuable,
        bool isEnemy,
        string? itemName,
        float currentScaleMultiplier,
        float deltaTimeSeconds)
    {
        if (!IsEnabled || (OnlyValuables && !isValuable) || ShouldExcludeFromScaling(isEnemy, itemName))
        {
            return new ShrinkCartEvaluation(1f, shouldAdjustMass: false, massMultiplier: 1f);
        }

        var targetScale = isInCart
            ? Math.Max(MinimumScaleMultiplier, Math.Min(1f, TargetScaleMultiplier))
            : 1f;

        var nextScale = MoveTowards(
            ClampPositive(currentScaleMultiplier, fallback: 1f),
            targetScale,
            ScaleSpeedPerSecond * Math.Max(0, deltaTimeSeconds));

        var shouldAdjustMass = isInCart && AdjustMass && nextScale < 1f;
        return new ShrinkCartEvaluation(
            nextScale,
            shouldAdjustMass,
            shouldAdjustMass ? MassMultiplier : 1f);
    }

    public bool ShouldBlockValueLoss(bool isInCart, bool isValuable)
    {
        return IsEnabled && CartGuardEnabled && isInCart && isValuable;
    }

    private static float MoveTowards(float current, float target, float maxDelta)
    {
        if (Math.Abs(target - current) <= maxDelta)
        {
            return target;
        }

        return current + Math.Sign(target - current) * maxDelta;
    }

    private static float ClampPositive(float value, float fallback)
    {
        return value > 0 && !float.IsNaN(value) && !float.IsInfinity(value) ? value : fallback;
    }

    private static bool ShouldExcludeFromScaling(bool isEnemy, string? itemName)
    {
        if (isEnemy)
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(itemName))
        {
            return false;
        }

        return itemName!.IndexOf("C.A.R.T. Cannon", StringComparison.OrdinalIgnoreCase) >= 0 ||
            itemName.IndexOf("C.A.R.T. Laser", StringComparison.OrdinalIgnoreCase) >= 0;
    }
}
