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
        if (!IsEnabled)
        {
            return new PingVisualSettings(
                Math.Max(0, originalAmount),
                Math.Max(0, originalFrequency),
                Math.Max(0, originalDuration));
        }

        return new PingVisualSettings(
            Math.Max(0, configuredAmount),
            Math.Max(0, configuredFrequency),
            Math.Max(0, configuredDuration));
    }
}
