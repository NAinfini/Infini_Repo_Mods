using System;

namespace REPOSuite.Core.Health;

public readonly struct HealthRegenEffectCadenceResult
{
    public HealthRegenEffectCadenceResult(bool shouldPlayEffect, int accumulatedHealSinceEffect, float secondsSinceEffect)
    {
        ShouldPlayEffect = shouldPlayEffect;
        AccumulatedHealSinceEffect = Math.Max(0, accumulatedHealSinceEffect);
        SecondsSinceEffect = Math.Max(0, secondsSinceEffect);
    }

    public bool ShouldPlayEffect { get; }

    public int AccumulatedHealSinceEffect { get; }

    public float SecondsSinceEffect { get; }
}

public sealed class HealthRegenEffectCadence
{
    public HealthRegenEffectCadence(
        int minHealForEffect,
        float maxSecondsBetweenEffects,
        int accumulatedHealSinceEffect,
        float secondsSinceEffect)
    {
        MinHealForEffect = Math.Max(1, minHealForEffect);
        MaxSecondsBetweenEffects = Math.Max(0.1f, maxSecondsBetweenEffects);
        AccumulatedHealSinceEffect = Math.Max(0, accumulatedHealSinceEffect);
        SecondsSinceEffect = Math.Max(0, secondsSinceEffect);
    }

    public int MinHealForEffect { get; }

    public float MaxSecondsBetweenEffects { get; }

    public int AccumulatedHealSinceEffect { get; }

    public float SecondsSinceEffect { get; }

    public HealthRegenEffectCadenceResult Tick(int healAmount, float deltaTimeSeconds)
    {
        if (healAmount <= 0)
        {
            return new HealthRegenEffectCadenceResult(false, AccumulatedHealSinceEffect, SecondsSinceEffect);
        }

        var nextAccumulated = AccumulatedHealSinceEffect + healAmount;
        var nextSeconds = SecondsSinceEffect + Math.Max(0, deltaTimeSeconds);
        if (nextAccumulated >= MinHealForEffect || nextSeconds >= MaxSecondsBetweenEffects)
        {
            return new HealthRegenEffectCadenceResult(true, 0, 0);
        }

        return new HealthRegenEffectCadenceResult(false, nextAccumulated, nextSeconds);
    }
}
