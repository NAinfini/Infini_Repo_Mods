namespace REPOSuite.Core.Flashlight;

public readonly struct FlashlightQolResult
{
    public FlashlightQolResult(float intensity, float range)
    {
        Intensity = intensity;
        Range = range;
    }

    public float Intensity { get; }

    public float Range { get; }
}
