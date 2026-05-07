using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using REPOSuite.Core.MorePlayers;

namespace InfiniMorePlayers;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniMorePlayersPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.moreplayers";
    public const string PluginName = "InfiniMorePlayers";
    public const string PluginVersion = "0.1.0";

    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<int>? _maxPlayers;
    private static ConfigEntry<int>? _hardLimit;
    private static bool _loggedCompatibility;
    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniMorePlayers", "Enabled", true, "Enable larger lobby player caps.");
        _maxPlayers = Config.Bind("InfiniMorePlayers", "MaxPlayers", 12, "Configured lobby player cap.");
        _hardLimit = Config.Bind("InfiniMorePlayers", "HardLimit", 16, "Safety cap for configured max players.");

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniMorePlayersPlugin).Assembly);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded.");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    internal static void Apply(GameManager gameManager)
    {
        if (gameManager is null || _enabled is null || _maxPlayers is null || _hardLimit is null)
        {
            return;
        }

        var policy = new MorePlayersPolicy(_enabled.Value, _maxPlayers.Value, _hardLimit.Value);
        var resolvedMaxPlayers = policy.ResolveMaxPlayers(GameManager.maxPlayersDefault);

        gameManager.maxPlayers = resolvedMaxPlayers;
        gameManager.maxPlayersPhoton = resolvedMaxPlayers;
        gameManager.matchmakingMaxPlayers = true;

        if (!_loggedCompatibility)
        {
            InfiniCorePlugin.SharedLogger.Info(PluginName, policy.BuildCompatibilityMessage());
            _loggedCompatibility = true;
        }
    }
}
