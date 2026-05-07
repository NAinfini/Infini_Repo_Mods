namespace InfiniSharedTeamUpgrades;

internal static class UpgradePatchHelpers
{
    public static void Record(string upgradeKey, object instance)
    {
        InfiniSharedTeamUpgradesPlugin.RecordUpgrade(upgradeKey, instance);
    }

    public static void Record(string upgradeKey, string eventId)
    {
        InfiniSharedTeamUpgradesPlugin.RecordUpgrade(upgradeKey, eventId);
    }
}
