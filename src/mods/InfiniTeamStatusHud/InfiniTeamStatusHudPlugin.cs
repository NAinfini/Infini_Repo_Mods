using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using UnityEngine;

namespace InfiniTeamStatusHud;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniTeamStatusHudPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.teamstatushud";
    public const string PluginName = "InfiniTeamStatusHud";
    public const string PluginVersion = "0.1.0";

    private static readonly AccessTools.FieldRef<PlayerHealth, int> HealthRef =
        AccessTools.FieldRefAccess<PlayerHealth, int>("health");

    private static readonly AccessTools.FieldRef<PlayerHealth, int> MaxHealthRef =
        AccessTools.FieldRefAccess<PlayerHealth, int>("maxHealth");

    private static readonly AccessTools.FieldRef<PlayerController, float> EnergyCurrentRef =
        AccessTools.FieldRefAccess<PlayerController, float>("EnergyCurrent");

    private static readonly AccessTools.FieldRef<PlayerController, float> EnergyStartRef =
        AccessTools.FieldRefAccess<PlayerController, float>("EnergyStart");

    private static readonly AccessTools.FieldRef<PhysGrabCart, int> ItemsInCartCountRef =
        AccessTools.FieldRefAccess<PhysGrabCart, int>("itemsInCartCount");

    private static readonly AccessTools.FieldRef<PhysGrabCart, int> CartHaulCurrentRef =
        AccessTools.FieldRefAccess<PhysGrabCart, int>("haulCurrent");

    private static readonly AccessTools.FieldRef<ExtractionPoint, int> HaulCurrentRef =
        AccessTools.FieldRefAccess<ExtractionPoint, int>("haulCurrent");

    private static readonly AccessTools.FieldRef<ExtractionPoint, int> HaulGoalRef =
        AccessTools.FieldRefAccess<ExtractionPoint, int>("haulGoal");

    private ConfigEntry<bool>? _enabled;
    private ConfigEntry<KeyCode>? _holdExpandedKey;
    private GUIStyle? _style;
    private PhysGrabCart? _cachedCart;
    private ExtractionPoint? _cachedExtraction;
    private float _nextReferenceRefreshAt;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniTeamStatusHud", "Enabled", true, "Show a compact HUD with verified local team status data.");
        _holdExpandedKey = Config.Bind("InfiniTeamStatusHud", "HoldExpandedKey", KeyCode.Tab, "Hold to show expanded known-value details.");
        InfiniCorePlugin.SharedLogger.Info(
            PluginName,
            "Compact HUD enabled with known local values only.");
    }

    private void OnGUI()
    {
        if (_enabled?.Value != true)
        {
            return;
        }

        _style ??= new GUIStyle(GUI.skin.box)
        {
            fontSize = 14,
            normal = { textColor = Color.white }
        };

        var expanded = _holdExpandedKey is not null && Input.GetKey(_holdExpandedKey.Value);
        if (expanded)
        {
            RefreshSceneReferences();
        }

        GUI.Box(new Rect(12, 12, expanded ? 360 : 260, expanded ? 154 : 86), BuildHudText(expanded), _style);
    }

    private void RefreshSceneReferences()
    {
        if (Time.time < _nextReferenceRefreshAt)
        {
            return;
        }

        _nextReferenceRefreshAt = Time.time + 1f;
        if (_cachedCart is null)
        {
            _cachedCart = Object.FindObjectOfType<PhysGrabCart>();
        }

        if (_cachedExtraction is null)
        {
            _cachedExtraction = Object.FindObjectOfType<ExtractionPoint>();
        }
    }

    private string BuildHudText(bool expanded)
    {
        var player = PlayerController.instance;
        var avatar = player?.playerAvatarScript;
        var health = avatar?.playerHealth;
        var healthText = health is null ? "HP: ?" : $"HP: {HealthRef(health)}/{MaxHealthRef(health)}";
        var staminaText = player is null ? "STA: ?" : $"STA: {EnergyCurrentRef(player):0}/{EnergyStartRef(player):0}";
        var timeText = RunManager.instance is null ? "Time: ?" : $"Level: {RunManager.instance.levelsCompleted}";

        if (!expanded)
        {
            return $"{healthText}\n{staminaText}\n{timeText}";
        }

        var cart = _cachedCart;
        var extraction = _cachedExtraction;
        var cartText = cart is null ? "Cart: ?" : $"Cart: {ItemsInCartCountRef(cart)} item(s), ${CartHaulCurrentRef(cart)}";
        var haulText = extraction is null ? "Haul: ?" : $"Haul: ${HaulCurrentRef(extraction)} / ${HaulGoalRef(extraction)}";

        return $"{healthText}\n{staminaText}\n{timeText}\n{cartText}\n{haulText}";
    }
}
