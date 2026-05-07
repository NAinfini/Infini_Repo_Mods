using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using REPOSuite.Core.Ping;

namespace InfiniPingSystem;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniPingSystemPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.pingsystem";
    public const string PluginName = "InfiniPingSystem";
    public const string PluginVersion = "0.1.0";

    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<float>? _pingAmount;
    private static ConfigEntry<float>? _pingFrequency;
    private static ConfigEntry<float>? _pingDuration;
    private static bool _loggedOverride;
    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniPingSystem", "Enabled", true, "Enable Ping Plus for built-in item pings.");
        _pingAmount = Config.Bind("InfiniPingSystem", "ItemPingAmount", 1.35f, "Visual amount for built-in item pings.");
        _pingFrequency = Config.Bind("InfiniPingSystem", "ItemPingFrequency", 10f, "Visual frequency for built-in item pings.");
        _pingDuration = Config.Bind("InfiniPingSystem", "ItemPingDuration", 1.5f, "Visual duration for built-in item pings.");

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniPingSystemPlugin).Assembly);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded. Built-in item Ping Plus is active.");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    internal static void ResolveItemPing(ref float amount, ref float frequency, ref float time)
    {
        var policy = new PingPolicy(
            _enabled?.Value == true,
            cooldownSeconds: 0,
            durationSeconds: _pingDuration?.Value ?? 1.5f,
            range: 0);

        var visual = policy.ResolveVisual(
            amount,
            frequency,
            time,
            _pingAmount?.Value ?? amount,
            _pingFrequency?.Value ?? frequency,
            _pingDuration?.Value ?? time);

        amount = visual.Amount;
        frequency = visual.Frequency;
        time = visual.Duration;

        if (_enabled?.Value == true && !_loggedOverride)
        {
            InfiniCorePlugin.SharedLogger.Info(PluginName, "Applied Ping Plus settings to built-in item pings.");
            _loggedOverride = true;
        }
    }
}
