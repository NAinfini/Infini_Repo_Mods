using BepInEx;
using BepInEx.Configuration;
using ExitGames.Client.Photon;
using HarmonyLib;
using InfiniCore;
using Photon.Pun;
using REPOSuite.Core.Upgrades;

namespace InfiniSharedTeamUpgrades;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniSharedTeamUpgradesPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.sharedteamupgrades";
    public const string PluginName = "InfiniSharedTeamUpgrades";
    public const string PluginVersion = "0.1.0";
    private const string UpgradeSnapshotProperty = "InfiniTeamUpgrades";

    private static readonly TeamUpgradeState State = new();
    private static ConfigEntry<bool>? _enabled;
    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniSharedTeamUpgrades", "Enabled", true, "Track team upgrade state for sharing and late-join sync.");

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniSharedTeamUpgradesPlugin).Assembly);
        TryMergeHostSnapshot();
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded. Known upgrades: {State.CreateSummary()}.");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    internal static void RecordUpgrade(string upgradeKey, object upgradeInstance)
    {
        if (_enabled?.Value != true || upgradeInstance is null)
        {
            return;
        }

        var eventId = $"{upgradeKey}:{upgradeInstance.GetHashCode()}";
        if (!State.ApplyUpgrade(upgradeKey, eventId, levels: 1))
        {
            return;
        }

        PublishSnapshot();
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"Recorded team upgrade {upgradeKey} level {State.GetLevel(upgradeKey)}. Snapshot: {State.CreateSummary()}.");
    }

    private static void TryMergeHostSnapshot()
    {
        if (PhotonNetwork.CurrentRoom?.CustomProperties is null)
        {
            return;
        }

        if (!PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue(UpgradeSnapshotProperty, out var serialized) || serialized is not string snapshotText)
        {
            return;
        }

        State.MergeFromHost(TeamUpgradeSnapshotSerializer.Deserialize(snapshotText));
    }

    private static void PublishSnapshot()
    {
        if (!PhotonNetwork.IsMasterClient || PhotonNetwork.CurrentRoom is null)
        {
            return;
        }

        var properties = new Hashtable
        {
            { UpgradeSnapshotProperty, TeamUpgradeSnapshotSerializer.Serialize(State.CreateSnapshot()) }
        };

        PhotonNetwork.CurrentRoom.SetCustomProperties(properties, null, null);
    }
}
