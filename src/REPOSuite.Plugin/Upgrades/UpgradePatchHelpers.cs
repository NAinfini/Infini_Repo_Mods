namespace REPOSuite.Plugin.Upgrades;

internal static class UpgradePatchHelpers
{
    public static void Record(string upgradeKey, object instance)
    {
        SharedTeamUpgradesModule.Instance?.RecordUpgrade(upgradeKey, instance);
    }
}
