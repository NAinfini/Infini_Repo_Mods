namespace InfiniSharedTeamUpgrades;

internal static class UpgradePatchHelpers
{
    public static void Record(string upgradeKey, object instance)
    {
        InfiniSharedTeamUpgradesPlugin.RecordUpgrade(upgradeKey, instance);
    }
}
