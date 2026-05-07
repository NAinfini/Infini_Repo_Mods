using System;

namespace REPOSuite.Core.Flashlight;

public sealed class FlashlightQolPolicy
{
    public FlashlightQolPolicy(bool isEnabled, float intensityMultiplier, float rangeMultiplier)
    {
        IsEnabled = isEnabled;
        IntensityMultiplier = Math.Max(0, intensityMultiplier);
        RangeMultiplier = Math.Max(0, rangeMultiplier);
    }

    public bool IsEnabled { get; }

    public float IntensityMultiplier { get; }

    public float RangeMultiplier { get; }

    public FlashlightQolResult Apply(float baseIntensity, float baseRange)
    {
        if (!IsEnabled)
        {
            return new FlashlightQolResult(baseIntensity, baseRange);
        }

        return new FlashlightQolResult(
            baseIntensity * IntensityMultiplier,
            baseRange * RangeMultiplier);
    }
}
