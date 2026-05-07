using BepInEx;
using BepInEx.Configuration;
using ExitGames.Client.Photon;
using HarmonyLib;
using InfiniCore;
using Photon.Pun;
using UnityEngine;

namespace InfiniLateJoin;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniLateJoinPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.latejoin";
    public const string PluginName = "InfiniLateJoin";
    public const string PluginVersion = "0.1.0";
    private const string LateJoinStateProperty = "InfiniLateJoinState";

    private static ConfigEntry<bool>? _enabled;
    private static readonly AccessTools.FieldRef<RunManager, bool> GameOverRef =
        AccessTools.FieldRefAccess<RunManager, bool>("gameOver");

    private static readonly AccessTools.FieldRef<RunManager, int> SaveLevelRef =
        AccessTools.FieldRefAccess<RunManager, int>("saveLevel");

    private static float _nextPublishTime;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniLateJoin", "Enabled", true, "Publish verified room/run state diagnostics for late join compatibility.");
        InfiniCorePlugin.SharedLogger.Info(
            PluginName,
            "Late join state diagnostics enabled. Host publishes run state; clients read it after joining.");
    }

    private void Update()
    {
        if (_enabled?.Value != true || Time.time < _nextPublishTime)
        {
            return;
        }

        _nextPublishTime = Time.time + 5f;

        if (PhotonNetwork.IsMasterClient && PhotonNetwork.CurrentRoom is not null)
        {
            PublishHostState();
        }
        else
        {
            ReadHostState();
        }
    }

    private static void PublishHostState()
    {
        var runManager = RunManager.instance;
        var levelName = runManager?.levelCurrent?.name ?? "unknown";
        var payload = runManager is null
            ? "unknown|0|False|-1"
            : $"{levelName}|{runManager.levelsCompleted}|{GameOverRef(runManager)}|{SaveLevelRef(runManager)}";
        PhotonNetwork.CurrentRoom.SetCustomProperties(new Hashtable { { LateJoinStateProperty, payload } }, null, null);
    }

    private static void ReadHostState()
    {
        if (PhotonNetwork.CurrentRoom?.CustomProperties is null ||
            !PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue(LateJoinStateProperty, out var payload) ||
            payload is not string state)
        {
            return;
        }

        InfiniCorePlugin.SharedLogger.Info(PluginName, $"Host late-join state: {state}.");
    }
}
