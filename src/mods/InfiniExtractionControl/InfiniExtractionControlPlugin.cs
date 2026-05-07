using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using REPOSuite.Core.Extraction;
using UnityEngine;

namespace InfiniExtractionControl;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniExtractionControlPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.extractioncontrol";
    public const string PluginName = "InfiniExtractionControl";
    public const string PluginVersion = "0.1.0";

    private static readonly ConditionalWeakTable<ExtractionPoint, ExtractionPointState> States = new();
    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<bool>? _requireSecondPress;
    private static ConfigEntry<float>? _confirmationWindowSeconds;
    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniExtractionControl", "Enabled", true, "Enable extraction activation safeguards.");
        _requireSecondPress = Config.Bind("InfiniExtractionControl", "RequireSecondPress", true, "Require a second extraction button press before activation.");
        _confirmationWindowSeconds = Config.Bind("InfiniExtractionControl", "ConfirmationWindowSeconds", 5f, "Seconds allowed between extraction confirmation presses.");

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniExtractionControlPlugin).Assembly);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded.");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    internal static bool ShouldAllowClick(ExtractionPoint extractionPoint)
    {
        if (extractionPoint is null || _enabled is null || _requireSecondPress is null || _confirmationWindowSeconds is null)
        {
            return true;
        }

        var state = States.GetOrCreateValue(extractionPoint);
        var policy = new ExtractionControlPolicy(
            _enabled.Value,
            _requireSecondPress.Value,
            _confirmationWindowSeconds.Value);

        var result = policy.Evaluate(Time.time, state.LastBlockedPressAtSeconds);
        state.LastBlockedPressAtSeconds = result.BlockedPressAtSeconds;

        if (!result.AllowActivation)
        {
            InfiniCorePlugin.SharedLogger.Info(PluginName, "Extraction activation blocked pending confirmation press.");
        }

        return result.AllowActivation;
    }

    private sealed class ExtractionPointState
    {
        public float? LastBlockedPressAtSeconds { get; set; }
    }
}
