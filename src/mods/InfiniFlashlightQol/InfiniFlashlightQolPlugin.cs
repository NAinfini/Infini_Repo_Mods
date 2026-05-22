using System;
using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;

namespace InfiniFlashlightQol;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniFlashlightQolPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.flashlightqol";
    public const string PluginName = "InfiniFlashlightQol";
    public const string PluginVersion = "0.1.0";

    internal static InfiniLog Log { get; private set; } = null!;

    private static readonly ConditionalWeakTable<FlashlightController, BaseValues> Bases = new();
    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<float>? _intensityMult;
    private static ConfigEntry<float>? _rangeMult;

    private void Awake()
    {
        Log = InfiniCorePlugin.CreateLog(PluginName);

        _enabled = Config.Bind("Flashlight", "Enabled", true, "Enable flashlight brightness/range tuning.");
        _intensityMult = Config.Bind("Flashlight", "IntensityMultiplier", 1.5f,
            new ConfigDescription("Multiplier for flashlight intensity.", new AcceptableValueRange<float>(0.25f, 5f)));
        _rangeMult = Config.Bind("Flashlight", "RangeMultiplier", 1.25f,
            new ConfigDescription("Multiplier for flashlight range.", new AcceptableValueRange<float>(0.25f, 5f)));

        Log.Config("Enabled", _enabled.Value);
        Log.Config("IntensityMultiplier", _intensityMult.Value);
        Log.Config("RangeMultiplier", _rangeMult.Value);

        new Harmony(PluginGuid).PatchAll(typeof(InfiniFlashlightQolPlugin).Assembly);
        Log.Lifecycle($"v{PluginVersion} loaded");
    }

    internal static void Apply(FlashlightController controller)
    {
        if (controller?.spotlight == null) return;
        if (_enabled?.Value != true)
        {
            Log.DebugOnce("apply_disabled", "Apply skipped — mod disabled");
            return;
        }

        var light = controller.spotlight;
        if (light.intensity <= 0f && light.range <= 0f) return;

        if (!Bases.TryGetValue(controller, out var baseVals) || baseVals.Intensity <= 0f)
        {
            if (light.intensity <= 0f) return;
            baseVals = new BaseValues(light.intensity, light.range);
            Bases.Remove(controller);
            Bases.Add(controller, baseVals);
            Log.Debug($"Cached base values: intensity={baseVals.Intensity:F1}, range={baseVals.Range:F1}");
        }

        light.intensity = baseVals.Intensity * (_intensityMult?.Value ?? 1f);
        light.range = baseVals.Range * (_rangeMult?.Value ?? 1f);
        Log.DebugOnce("apply_ok", $"Flashlight tuned: intensity={light.intensity:F1}, range={light.range:F1}");
    }

    private sealed class BaseValues
    {
        public float Intensity { get; }
        public float Range { get; }
        public BaseValues(float intensity, float range) { Intensity = intensity; Range = range; }
    }
}

[HarmonyPatch(typeof(FlashlightController), "LightOn")]
internal static class FlashlightLightOnPatch
{
    private static void Postfix(FlashlightController __instance)
    {
        try
        {
            InfiniFlashlightQolPlugin.Apply(__instance);
        }
        catch (Exception ex)
        {
            InfiniFlashlightQolPlugin.Log.Error("FlashlightController.LightOn patch failed", ex);
        }
    }
}

[HarmonyPatch(typeof(FlashlightController), "Update")]
internal static class FlashlightUpdatePatch
{
    private static void Postfix(FlashlightController __instance)
    {
        try
        {
            if (__instance?.spotlight == null) return;
            if (__instance.spotlight.intensity <= 0f) return;
            InfiniFlashlightQolPlugin.Apply(__instance);
        }
        catch (Exception ex)
        {
            InfiniFlashlightQolPlugin.Log.Error("FlashlightController.Update patch failed", ex);
        }
    }
}
