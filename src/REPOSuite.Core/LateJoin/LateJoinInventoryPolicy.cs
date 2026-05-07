namespace REPOSuite.Core.LateJoin;

public sealed class LateJoinInventoryPolicy
{
    public LateJoinInventoryPolicy(bool clearInventory)
    {
        ClearInventory = clearInventory;
    }

    public bool ClearInventory { get; }

    public bool ShouldClearInventory()
    {
        return ClearInventory;
    }

    public string BuildStatusMessage()
    {
        return ClearInventory
            ? "Late joiners start with empty inventory; no item replay is attempted."
            : "Late joiner inventory clearing is disabled.";
    }
}
