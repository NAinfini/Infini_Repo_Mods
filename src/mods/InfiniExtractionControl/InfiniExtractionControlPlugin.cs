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
    private static ConfigEntry<bool>? _requireConfirmButton;
    private static ConfigEntry<float>? _confirmationWindowSeconds;
    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniExtractionControl", "Enabled", true, "Enable extraction activation safeguards.");
        _requireConfirmButton = Config.Bind("InfiniExtractionControl", "RequireConfirmButton", true, "Require the spawned confirm button before extraction activation.");
        _confirmationWindowSeconds = Config.Bind("InfiniExtractionControl", "ConfirmationWindowSeconds", 5f, new ConfigDescription("Seconds allowed after pressing the confirm button.", new AcceptableValueRange<float>(1f, 30f)));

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
        if (extractionPoint is null || _enabled is null || _requireConfirmButton is null || _confirmationWindowSeconds is null)
        {
            return true;
        }

        var state = States.GetOrCreateValue(extractionPoint);
        var policy = new ExtractionControlPolicy(
            _enabled.Value,
            _requireConfirmButton.Value,
            _confirmationWindowSeconds.Value);

        var result = policy.EvaluateConfirmedButton(Time.time, state.ConfirmedAtSeconds);

        if (!result.AllowActivation)
        {
            InfiniCorePlugin.SharedLogger.Info(PluginName, "Extraction activation blocked pending confirm button.");
        }

        return result.AllowActivation;
    }

    internal static void EnsureConfirmButton(ExtractionPoint extractionPoint)
    {
        if (extractionPoint is null || _enabled?.Value != true || _requireConfirmButton?.Value != true)
        {
            return;
        }

        var state = States.GetOrCreateValue(extractionPoint);
        if (state.Button is not null)
        {
            return;
        }

        var button = GameObject.CreatePrimitive(PrimitiveType.Cube);
        button.name = "Infini Extraction Confirm Button";
        button.transform.SetParent(extractionPoint.transform, worldPositionStays: false);
        button.transform.localPosition = new Vector3(0f, 1.1f, 0.85f);
        button.transform.localRotation = Quaternion.identity;
        button.transform.localScale = new Vector3(0.45f, 0.18f, 0.45f);

        var renderer = button.GetComponent<MeshRenderer>();
        if (renderer is not null)
        {
            renderer.material.color = new Color(0.1f, 0.75f, 0.25f, 1f);
        }

        var confirm = button.AddComponent<ExtractionConfirmButton>();
        confirm.Bind(extractionPoint);
        state.Button = button;
        InfiniCorePlugin.SharedLogger.Info(PluginName, "Created extraction confirm button.");
    }

    internal static void Confirm(ExtractionPoint extractionPoint)
    {
        if (extractionPoint is null)
        {
            return;
        }

        var state = States.GetOrCreateValue(extractionPoint);
        state.ConfirmedAtSeconds = Time.time;
        InfiniCorePlugin.SharedLogger.Info(PluginName, "Extraction confirmed. Activate extraction now.");
    }

    private sealed class ExtractionPointState
    {
        public float? ConfirmedAtSeconds { get; set; }

        public GameObject? Button { get; set; }
    }
}
