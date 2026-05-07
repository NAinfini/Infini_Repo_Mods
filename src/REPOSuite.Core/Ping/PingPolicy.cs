using System;

namespace REPOSuite.Core.Ping;

public sealed class PingPolicy
{
    public PingPolicy(bool isEnabled, float cooldownSeconds, float durationSeconds, float range)
    {
        IsEnabled = isEnabled;
        CooldownSeconds = Math.Max(0, cooldownSeconds);
        DurationSeconds = Math.Max(0, durationSeconds);
        Range = Math.Max(0, range);
    }

    public bool IsEnabled { get; }

    public float CooldownSeconds { get; }

    public float DurationSeconds { get; }

    public float Range { get; }

    public bool CanCreatePing(float nowSeconds, float? lastPingSeconds)
    {
        return IsEnabled && (!lastPingSeconds.HasValue || Math.Max(0, nowSeconds) - lastPingSeconds.Value >= CooldownSeconds);
    }

    public bool IsExpired(float createdAtSeconds, float nowSeconds)
    {
        return Math.Max(0, nowSeconds) - Math.Max(0, createdAtSeconds) > DurationSeconds;
    }

    public PingVisualSettings ResolveVisual(
        float originalAmount,
        float originalFrequency,
        float originalDuration,
        float configuredAmount,
        float configuredFrequency,
        float configuredDuration)
    {
        return ResolveVisual(
            originalAmount,
            originalFrequency,
            originalDuration,
            configuredAmount,
            configuredFrequency,
            configuredDuration,
            float.MaxValue,
            float.MaxValue,
            float.MaxValue);
    }

    public PingVisualSettings ResolveVisual(
        float originalAmount,
        float originalFrequency,
        float originalDuration,
        float configuredAmount,
        float configuredFrequency,
        float configuredDuration,
        float maxAmount,
        float maxFrequency,
        float maxDuration)
    {
        if (!IsEnabled)
        {
            return new PingVisualSettings(
                Clamp(originalAmount, maxAmount),
                Clamp(originalFrequency, maxFrequency),
                Clamp(originalDuration, maxDuration));
        }

        return new PingVisualSettings(
            Clamp(configuredAmount, maxAmount),
            Clamp(configuredFrequency, maxFrequency),
            Clamp(configuredDuration, maxDuration));
    }

    private static float Clamp(float value, float max)
    {
        return Math.Min(Math.Max(0, value), Math.Max(0, max));
    }
}
