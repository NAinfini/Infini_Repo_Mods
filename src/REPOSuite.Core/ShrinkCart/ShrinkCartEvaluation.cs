namespace REPOSuite.Core.ShrinkCart;

public sealed class ShrinkCartEvaluation
{
    public ShrinkCartEvaluation(float scaleMultiplier, bool shouldAdjustMass, float massMultiplier)
    {
        ScaleMultiplier = scaleMultiplier;
        ShouldAdjustMass = shouldAdjustMass;
        MassMultiplier = massMultiplier;
    }

    public float ScaleMultiplier { get; }

    public bool ShouldAdjustMass { get; }

    public float MassMultiplier { get; }
}
