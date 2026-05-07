using System.Runtime.CompilerServices;
using BepInEx.Configuration;
using REPOSuite.Core.Extraction;
using REPOSuite.Core.Logging;
using UnityEngine;

namespace REPOSuite.Plugin.Extraction;

internal sealed class ExtractionControlModule
{
    private const string ModuleName = "ExtractionControl";

    private readonly ConditionalWeakTable<ExtractionPoint, ExtractionPointState> _states = new();
    private readonly SuiteLogger _logger;
    private readonly ConfigEntry<bool> _enabled;
    private readonly ConfigEntry<bool> _requireConfirmButton;
    private readonly ConfigEntry<float> _confirmationWindowSeconds;

    public ExtractionControlModule(ConfigFile config, SuiteLogger logger)
    {
        _logger = logger;
        _enabled = config.Bind("Extraction Control", "Enabled", true, "Enable extraction activation safeguards.");
        _requireConfirmButton = config.Bind("Extraction Control", "RequireConfirmButton", true, "Require the spawned confirm button before extraction activation.");
        _confirmationWindowSeconds = config.Bind("Extraction Control", "ConfirmationWindowSeconds", 5f, "Seconds allowed after pressing the confirm button.");
    }

    public static ExtractionControlModule? Instance { get; private set; }

    public bool IsEnabled => _enabled.Value;

    public static void Initialize(ConfigFile config, SuiteLogger logger)
    {
        Instance = new ExtractionControlModule(config, logger);
        logger.Info(ModuleName, "Extraction Control module initialized.");
    }

    public bool ShouldAllowClick(ExtractionPoint extractionPoint)
    {
        if (extractionPoint is null)
        {
            return true;
        }

        var state = _states.GetOrCreateValue(extractionPoint);
        var policy = new ExtractionControlPolicy(
            _enabled.Value,
            _requireConfirmButton.Value,
            _confirmationWindowSeconds.Value);

        var result = policy.EvaluateConfirmedButton(Time.time, state.ConfirmedAtSeconds);

        if (!result.AllowActivation)
        {
            _logger.Info(ModuleName, "Extraction activation blocked pending confirm button.");
        }

        return result.AllowActivation;
    }

    public void EnsureConfirmButton(ExtractionPoint extractionPoint)
    {
        if (extractionPoint is null || _enabled.Value != true || _requireConfirmButton.Value != true)
        {
            return;
        }

        var state = _states.GetOrCreateValue(extractionPoint);
        if (state.Button is not null)
        {
            return;
        }

        var button = GameObject.CreatePrimitive(PrimitiveType.Cube);
        button.name = "REPOSuite Extraction Confirm Button";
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
        confirm.Bind(extractionPoint, this);
        state.Button = button;
        _logger.Info(ModuleName, "Created extraction confirm button.");
    }

    public void Confirm(ExtractionPoint extractionPoint)
    {
        if (extractionPoint is null)
        {
            return;
        }

        var state = _states.GetOrCreateValue(extractionPoint);
        state.ConfirmedAtSeconds = Time.time;
        _logger.Info(ModuleName, "Extraction confirmed. Activate extraction now.");
    }

    private sealed class ExtractionPointState
    {
        public float? ConfirmedAtSeconds { get; set; }

        public GameObject? Button { get; set; }
    }
}
