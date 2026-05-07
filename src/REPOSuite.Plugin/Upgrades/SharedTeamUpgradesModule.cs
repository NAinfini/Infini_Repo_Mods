using BepInEx.Configuration;
using ExitGames.Client.Photon;
using Photon.Pun;
using REPOSuite.Core.Logging;
using REPOSuite.Core.Upgrades;

namespace REPOSuite.Plugin.Upgrades;

internal sealed class SharedTeamUpgradesModule
{
    private const string ModuleName = "SharedTeamUpgrades";
    private const string UpgradeSnapshotProperty = "REPOSuiteTeamUpgrades";

    private readonly TeamUpgradeState _state = new();
    private readonly SuiteLogger _logger;
    private readonly ConfigEntry<bool> _enabled;

    public SharedTeamUpgradesModule(ConfigFile config, SuiteLogger logger)
    {
        _logger = logger;
        _enabled = config.Bind("Shared Team Upgrades", "Enabled", true, "Track team upgrade state for sharing and late-join sync.");
    }

    public static SharedTeamUpgradesModule? Instance { get; private set; }

    public bool IsEnabled => _enabled.Value;

    public static void Initialize(ConfigFile config, SuiteLogger logger)
    {
        Instance = new SharedTeamUpgradesModule(config, logger);
        logger.Info(ModuleName, "Shared Team Upgrades module initialized.");
    }

    public void RecordUpgrade(string upgradeKey, object upgradeInstance)
    {
        if (!_enabled.Value || upgradeInstance is null)
        {
            return;
        }

        var eventId = $"{upgradeKey}:{upgradeInstance.GetHashCode()}";
        if (!_state.ApplyUpgrade(upgradeKey, eventId, levels: 1))
        {
            return;
        }

        PublishSnapshot();
        _logger.Info(ModuleName, $"Recorded team upgrade {upgradeKey} level {_state.GetLevel(upgradeKey)}.");
    }

    private void PublishSnapshot()
    {
        if (!PhotonNetwork.IsMasterClient || PhotonNetwork.CurrentRoom is null)
        {
            return;
        }

        var properties = new Hashtable
        {
            { UpgradeSnapshotProperty, TeamUpgradeSnapshotSerializer.Serialize(_state.CreateSnapshot()) }
        };

        PhotonNetwork.CurrentRoom.SetCustomProperties(properties, null, null);
    }
}
