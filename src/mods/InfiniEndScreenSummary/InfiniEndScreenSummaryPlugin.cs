using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using System.Collections.Generic;
using REPOSuite.Core.EndScreen;
using UnityEngine;

namespace InfiniEndScreenSummary;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniEndScreenSummaryPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.endscreensummary";
    public const string PluginName = "InfiniEndScreenSummary";
    public const string PluginVersion = "0.1.0";

    private static readonly AccessTools.FieldRef<EnemyHealth, PlayerAvatar> EnemyHurtPlayerRef =
        AccessTools.FieldRefAccess<EnemyHealth, PlayerAvatar>("onObjectHurtPlayer");

    private static readonly AccessTools.FieldRef<EnemyHealth, int> EnemyHealthCurrentRef =
        AccessTools.FieldRefAccess<EnemyHealth, int>("healthCurrent");

    private static readonly AccessTools.FieldRef<EnemyHealth, bool> EnemyDeadRef =
        AccessTools.FieldRefAccess<EnemyHealth, bool>("dead");

    private static readonly AccessTools.FieldRef<PlayerHealth, PlayerAvatar> PlayerAvatarRef =
        AccessTools.FieldRefAccess<PlayerHealth, PlayerAvatar>("playerAvatar");

    private static readonly AccessTools.FieldRef<PhysGrabObjectImpactDetector, PhysGrabObject> ImpactPhysGrabObjectRef =
        AccessTools.FieldRefAccess<PhysGrabObjectImpactDetector, PhysGrabObject>("physGrabObject");

    private static readonly AccessTools.FieldRef<PhysGrabObject, PlayerAvatar> LastPlayerGrabbingRef =
        AccessTools.FieldRefAccess<PhysGrabObject, PlayerAvatar>("lastPlayerGrabbing");

    private static readonly AccessTools.FieldRef<ValuableObject, float> DollarValueCurrentRef =
        AccessTools.FieldRefAccess<ValuableObject, float>("dollarValueCurrent");

    private static readonly AccessTools.FieldRef<ValuableObject, Dictionary<PhysGrabber, float>> PlayerGrabbedTimeRef =
        AccessTools.FieldRefAccess<ValuableObject, Dictionary<PhysGrabber, float>>("playerGrabbedTime");

    private static readonly AccessTools.FieldRef<ValuableObject, Dictionary<PhysGrabCart, Dictionary<PhysGrabber, float>>> CartSnapshotsRef =
        AccessTools.FieldRefAccess<ValuableObject, Dictionary<PhysGrabCart, Dictionary<PhysGrabber, float>>>("cartSnapshots");

    private static readonly AccessTools.FieldRef<ValuableObject, PhysGrabObjectImpactDetector> ValuableImpactDetectorRef =
        AccessTools.FieldRefAccess<ValuableObject, PhysGrabObjectImpactDetector>("impactDetector");

    private static readonly AccessTools.FieldRef<PhysGrabObjectImpactDetector, PhysGrabCart> CurrentCartRef =
        AccessTools.FieldRefAccess<PhysGrabObjectImpactDetector, PhysGrabCart>("currentCart");

    private static readonly AccessTools.FieldRef<PhysGrabber, PlayerAvatar> GrabberPlayerAvatarRef =
        AccessTools.FieldRefAccess<PhysGrabber, PlayerAvatar>("playerAvatar");

    private static readonly AccessTools.FieldRef<PlayerAvatar, string> PlayerNameRef =
        AccessTools.FieldRefAccess<PlayerAvatar, string>("playerName");

    private static readonly AccessTools.FieldRef<PlayerAvatar, string> SteamIdRef =
        AccessTools.FieldRefAccess<PlayerAvatar, string>("steamID");

    private static readonly LevelSummaryTracker Tracker = new();
    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<bool>? _showModal;
    private static ConfigEntry<float>? _modalAutoHideSeconds;
    private static ConfigEntry<KeyboardShortcut>? _reopenModalKey;
    private static float _levelStartSeconds;
    private static string? _lastEnemyDamagePlayer;
    private static readonly HashSet<int> RecordedValuables = new();
    private static LevelSummary? _lastSummary;
    private static string _lastSummaryModalText = string.Empty;
    private static bool _modalVisible;
    private static float _modalHideAt;
    private static Vector2 _modalScroll;
    private static Rect _modalRect = new(120f, 80f, 560f, 520f);
    private static GUIStyle? _modalTextStyle;
    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniEndScreenSummary", "Enabled", true, "Track reliable end-of-level summary stats.");
        _showModal = Config.Bind("InfiniEndScreenSummary", "ShowModal", true, "Show an IMGUI level summary modal when a level ends.");
        _modalAutoHideSeconds = Config.Bind("InfiniEndScreenSummary", "ModalAutoHideSeconds", 0f, new ConfigDescription("Seconds before the summary modal auto-hides. Set to 0 to keep it open until closed.", new AcceptableValueRange<float>(0f, 120f)));
        _reopenModalKey = Config.Bind("InfiniEndScreenSummary", "ReopenModalKey", new KeyboardShortcut(KeyCode.F8), "Key used to reopen the last level summary modal.");
        _levelStartSeconds = Time.time;

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniEndScreenSummaryPlugin).Assembly);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded.");
    }

    private void Update()
    {
        if (_enabled?.Value != true)
        {
            return;
        }

        if (_reopenModalKey?.Value.IsDown() == true && _lastSummary is not null)
        {
            ShowSummaryModal(_lastSummary);
        }

        if (_modalVisible && _modalHideAt > 0 && Time.time >= _modalHideAt)
        {
            _modalVisible = false;
        }
    }

    private void OnGUI()
    {
        if (_enabled?.Value != true || _showModal?.Value != true || !_modalVisible || string.IsNullOrWhiteSpace(_lastSummaryModalText))
        {
            return;
        }

        _modalRect = GUI.ModalWindow(GetHashCode(), _modalRect, DrawSummaryWindow, "Infini Level Summary");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    internal static void ResetLevel()
    {
        if (_enabled?.Value != true)
        {
            return;
        }

        Tracker.Reset();
        _levelStartSeconds = Time.time;
        _lastEnemyDamagePlayer = null;
        RecordedValuables.Clear();
    }

    internal static void RecordEnemyDamage(EnemyHealth enemyHealth, int damage)
    {
        if (_enabled?.Value != true || enemyHealth is null)
        {
            return;
        }

        var playerId = GetPlayerId(EnemyHurtPlayerRef(enemyHealth));
        if (playerId == "unknown")
        {
            return;
        }

        var actualDamage = Mathf.Min(Mathf.Max(0, damage), Mathf.Max(0, EnemyHealthCurrentRef(enemyHealth)));
        Tracker.RecordEnemyDamage(playerId, actualDamage);
        _lastEnemyDamagePlayer = playerId;
    }

    internal static void RecordEnemyDeath(EnemyHealth enemyHealth)
    {
        if (_enabled?.Value != true || enemyHealth is null || EnemyDeadRef(enemyHealth))
        {
            return;
        }

        var playerId = GetPlayerId(EnemyHurtPlayerRef(enemyHealth));
        if (playerId == "unknown")
        {
            playerId = _lastEnemyDamagePlayer ?? "unknown";
        }

        if (playerId != "unknown")
        {
            Tracker.RecordEnemyKill(playerId);
        }
    }

    internal static void RecordPlayerDamage(PlayerHealth playerHealth, int damage)
    {
        if (_enabled?.Value != true || playerHealth is null)
        {
            return;
        }

        Tracker.RecordDamageTaken(GetPlayerId(PlayerAvatarRef(playerHealth)), damage);
    }

    internal static void RecordPlayerDeath(PlayerAvatar playerAvatar)
    {
        if (_enabled?.Value != true)
        {
            return;
        }

        Tracker.RecordDeath(GetPlayerId(playerAvatar));
    }

    internal static void RecordValueLost(PhysGrabObjectImpactDetector impactDetector, float valueLost)
    {
        if (_enabled?.Value != true || impactDetector is null || !impactDetector.isValuable)
        {
            return;
        }

        var physGrabObject = ImpactPhysGrabObjectRef(impactDetector);
        var playerId = GetPlayerId(physGrabObject is null ? null : LastPlayerGrabbingRef(physGrabObject));
        Tracker.RecordValueLost(playerId, Mathf.RoundToInt(valueLost));
    }

    internal static void RecordValuableExtracted(ValuableObject valuableObject)
    {
        if (_enabled?.Value != true || valuableObject is null)
        {
            return;
        }

        var objectId = valuableObject.GetInstanceID();
        if (!RecordedValuables.Add(objectId))
        {
            return;
        }

        var value = Mathf.RoundToInt(DollarValueCurrentRef(valuableObject));
        var weights = GetValuableWeights(valuableObject);
        foreach (var share in ValuableAttributionAllocator.AllocateByWeights(weights, value))
        {
            Tracker.RecordValuableExtracted(share.PlayerId, share.Value);
        }
    }

    internal static void LogSummary()
    {
        if (_enabled?.Value != true)
        {
            return;
        }

        var summary = Tracker.BuildSummary(Time.time - _levelStartSeconds);
        _lastSummary = summary;
        ShowSummaryModal(summary);
        InfiniCorePlugin.SharedLogger.Info(PluginName, LevelSummaryFormatter.FormatPlainText(summary).TrimEnd());
    }

    private static void ShowSummaryModal(LevelSummary summary)
    {
        if (_showModal?.Value != true)
        {
            return;
        }

        _lastSummaryModalText = LevelSummaryModalFormatter.FormatModalText(summary);
        _modalVisible = true;
        _modalScroll = Vector2.zero;

        var autoHideSeconds = Mathf.Max(0, _modalAutoHideSeconds?.Value ?? 0);
        _modalHideAt = autoHideSeconds <= 0 ? 0 : Time.time + autoHideSeconds;

        var width = Mathf.Clamp(Screen.width * 0.72f, 420f, 760f);
        var height = Mathf.Clamp(Screen.height * 0.72f, 320f, 640f);
        _modalRect = new Rect((Screen.width - width) / 2f, (Screen.height - height) / 2f, width, height);
    }

    private static void DrawSummaryWindow(int windowId)
    {
        EnsureModalStyles();

        GUILayout.BeginVertical();
        _modalScroll = GUILayout.BeginScrollView(_modalScroll, GUILayout.ExpandHeight(true));
        GUILayout.Label(_lastSummaryModalText, _modalTextStyle);
        GUILayout.EndScrollView();

        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("Close", GUILayout.Width(120f), GUILayout.Height(32f)))
        {
            _modalVisible = false;
        }

        GUILayout.EndHorizontal();
        GUILayout.EndVertical();

        GUI.DragWindow(new Rect(0, 0, 10000, 24));
    }

    private static void EnsureModalStyles()
    {
        _modalTextStyle ??= new GUIStyle(GUI.skin.label)
        {
            wordWrap = true,
            fontSize = 14,
            normal = { textColor = Color.white }
        };
    }

    private static string GetPlayerId(PlayerAvatar? playerAvatar)
    {
        if (playerAvatar is null)
        {
            return "unknown";
        }

        var playerName = PlayerNameRef(playerAvatar);
        if (!string.IsNullOrWhiteSpace(playerName))
        {
            return playerName;
        }

        var steamId = SteamIdRef(playerAvatar);
        return string.IsNullOrWhiteSpace(steamId) ? "unknown" : steamId;
    }

    private static IEnumerable<KeyValuePair<string, float>> GetValuableWeights(ValuableObject valuableObject)
    {
        var impactDetector = ValuableImpactDetectorRef(valuableObject);
        var currentCart = impactDetector is null ? null : CurrentCartRef(impactDetector);
        if (currentCart is not null && CartSnapshotsRef(valuableObject).TryGetValue(currentCart, out var cartWeights))
        {
            return ConvertGrabberWeights(cartWeights);
        }

        return ConvertGrabberWeights(PlayerGrabbedTimeRef(valuableObject));
    }

    private static IEnumerable<KeyValuePair<string, float>> ConvertGrabberWeights(Dictionary<PhysGrabber, float> grabberWeights)
    {
        foreach (var pair in grabberWeights)
        {
            if (pair.Key is null)
            {
                continue;
            }

            yield return new KeyValuePair<string, float>(GetPlayerId(GrabberPlayerAvatarRef(pair.Key)), pair.Value);
        }
    }
}
