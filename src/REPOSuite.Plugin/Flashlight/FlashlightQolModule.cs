using System.Runtime.CompilerServices;
using BepInEx.Configuration;
using REPOSuite.Core.Flashlight;
using REPOSuite.Core.Logging;
using UnityEngine;

namespace REPOSuite.Plugin.Flashlight;

internal sealed class FlashlightQolModule
{
    private const string ModuleName = "FlashlightQol";

    private readonly ConditionalWeakTable<FlashlightController, FlashlightState> _states = new();
    private readonly SuiteLogger _logger;
    private readonly ConfigEntry<bool> _enabled;
    private readonly ConfigEntry<float> _intensityMultiplier;
    private readonly ConfigEntry<float> _rangeMultiplier;
    private bool _loggedEnabled;

    public FlashlightQolModule(ConfigFile config, SuiteLogger logger)
    {
        _logger = logger;
        _enabled = config.Bind("Flashlight QoL", "Enabled", true, "Enable flashlight brightness and range tuning.");
        _intensityMultiplier = config.Bind("Flashlight QoL", "IntensityMultiplier", 1.5f, "Multiplier applied to flashlight intensity.");
        _rangeMultiplier = config.Bind("Flashlight QoL", "RangeMultiplier", 1.25f, "Multiplier applied to flashlight range.");
    }

    public static FlashlightQolModule? Instance { get; private set; }

    public bool IsEnabled => _enabled.Value;

    public static void Initialize(ConfigFile config, SuiteLogger logger)
    {
        Instance = new FlashlightQolModule(config, logger);
        logger.Info(ModuleName, "Flashlight QoL module initialized.");
    }

    public void Apply(FlashlightController controller)
    {
        if (controller is null || controller.spotlight is null)
        {
            return;
        }

        var state = _states.GetValue(controller, key => new FlashlightState(key.spotlight.intensity, key.spotlight.range));
        var policy = new FlashlightQolPolicy(_enabled.Value, _intensityMultiplier.Value, _rangeMultiplier.Value);
        var result = policy.Apply(state.BaseIntensity, state.BaseRange);

        controller.spotlight.intensity = result.Intensity;
        controller.spotlight.range = result.Range;

        if (!_loggedEnabled && _enabled.Value && controller.LightActive)
        {
            _logger.Info(ModuleName, "Flashlight QoL applied local light settings.");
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
