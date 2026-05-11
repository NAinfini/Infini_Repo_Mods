using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using Photon.Pun;
using Photon.Realtime;

namespace InfiniMorePlayers;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniMorePlayersPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.moreplayers";
    public const string PluginName = "InfiniMorePlayers";
    public const string PluginVersion = "0.1.0";

    internal static InfiniLog Log { get; private set; } = null!;

    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<int>? _maxPlayers;

    private void Awake()
    {
        Log = InfiniCorePlugin.CreateLog(PluginName);

        _enabled = Config.Bind("InfiniMorePlayers", "Enabled", true, "Enable larger lobby player caps.");
        _maxPlayers = Config.Bind("InfiniMorePlayers", "MaxPlayers", 6,
            new ConfigDescription("Configured lobby player cap.", new AcceptableValueRange<int>(1, 16)));

        Log.Config("Enabled", _enabled.Value);
        Log.Config("MaxPlayers", _maxPlayers.Value);

        new Harmony(PluginGuid).PatchAll(typeof(InfiniMorePlayersPlugin).Assembly);
        Log.Lifecycle($"v{PluginVersion} loaded");
    }

    internal static void Apply(GameManager gameManager)
    {
        if (gameManager == null || _enabled?.Value != true) return;

        var target = _maxPlayers?.Value ?? 6;
        try
        {
            gameManager.maxPlayersPhoton = target;
            gameManager.SetMaxPlayers(target);
            Log.Info($"Applied MaxPlayers={target}");
        }
        catch (Exception ex)
        {
            Log.Error("Failed to set max players", ex);
        }
    }

    internal static int GetMaxPlayers() => _maxPlayers?.Value ?? 6;
}
