using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using REPOSuite.Core.Flashlight;

namespace InfiniFlashlightQol;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniFlashlightQolPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.flashlightqol";
    public const string PluginName = "InfiniFlashlightQol";
    public const string PluginVersion = "0.1.0";

    private static readonly ConditionalWeakTable<FlashlightController, FlashlightState> States = new();
    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<float>? _intensityMultiplier;
    private static ConfigEntry<float>? _rangeMultiplier;
    private static bool _loggedEnabled;
    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniFlashlightQol", "Enabled", true, "Enable flashlight brightness and range tuning.");
        _intensityMultiplier = Config.Bind("InfiniFlashlightQol", "IntensityMultiplier", 1.5f, new ConfigDescription("Multiplier applied to flashlight intensity.", new AcceptableValueRange<float>(0.25f, 5f)));
        _rangeMultiplier = Config.Bind("InfiniFlashlightQol", "RangeMultiplier", 1.25f, new ConfigDescription("Multiplier applied to flashlight range.", new AcceptableValueRange<float>(0.25f, 5f)));

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniFlashlightQolPlugin).Assembly);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded.");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    internal static void Apply(FlashlightController controller)
    {
        if (controller is null || controller.spotlight is null || _enabled is null || _intensityMultiplier is null || _rangeMultiplier is null)
        {
            return;
        }

        var state = States.GetValue(controller, key => new FlashlightState(key.spotlight.intensity, key.spotlight.range));
        var policy = new FlashlightQolPolicy(_enabled.Value, _intensityMultiplier.Value, _rangeMultiplier.Value);
        var result = policy.Apply(state.BaseIntensity, state.BaseRange);

        controller.spotlight.intensity = result.Intensity;
        controller.spotlight.range = result.Range;

        if (!_loggedEnabled && _enabled.Value && controller.LightActive)
        {
            InfiniCorePlugin.SharedLogger.Info(PluginName, "Flashlight QoL applied local light settings.");
            _loggedEnabled = true;
        }
    }

    private sealed class FlashlightState
    {
        public FlashlightState(float baseIntensity, float baseRange)
        {
            BaseIntensity = baseIntensity;
            BaseRange = baseRange;
        }

        public float BaseIntensity { get; }

        public float BaseRange { get; }
    }
}
