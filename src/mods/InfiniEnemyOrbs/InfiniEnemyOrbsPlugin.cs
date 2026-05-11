using System;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;

namespace InfiniEnemyOrbs;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniEnemyOrbsPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.enemyorbs";
    public const string PluginName = "InfiniEnemyOrbs";
    public const string PluginVersion = "0.1.0";

    internal static InfiniLog Log { get; private set; } = null!;

    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<int>? _maxOrbs;

    internal static bool IsEnabled => _enabled?.Value == true;

    private void Awake()
    {
        Log = InfiniCorePlugin.CreateLog(PluginName);

        _enabled = Config.Bind("EnemyOrbs", "Enabled", true, "Enable increased enemy orb drops.");
        _maxOrbs = Config.Bind("EnemyOrbs", "MaxOrbs", 10,
            new ConfigDescription("Maximum orbs an enemy can drop (game default is 3).", new AcceptableValueRange<int>(1, 100)));

        Log.Config("Enabled", _enabled.Value);
        Log.Config("MaxOrbs", _maxOrbs.Value);

        new Harmony(PluginGuid).PatchAll(typeof(InfiniEnemyOrbsPlugin).Assembly);
        Log.Lifecycle($"v{PluginVersion} loaded");
    }

    internal static int GetMaxOrbs()
    {
        return _maxOrbs?.Value ?? 10;
    }
}
