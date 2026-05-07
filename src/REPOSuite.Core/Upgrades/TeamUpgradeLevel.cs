namespace REPOSuite.Core.Upgrades;

public sealed class TeamUpgradeLevel
{
    public TeamUpgradeLevel(string upgradeKey, int level)
    {
        UpgradeKey = TeamUpgradeState.NormalizeUpgradeKey(upgradeKey);
        Level = level < 0 ? 0 : level;
    }

    public string UpgradeKey { get; }

    public int Level { get; }
}
