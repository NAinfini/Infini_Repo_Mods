using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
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

    private static readonly AccessTools.FieldRef<PlayerAvatar, string> PlayerNameRef =
        AccessTools.FieldRefAccess<PlayerAvatar, string>("playerName");

    private static readonly AccessTools.FieldRef<PlayerAvatar, string> SteamIdRef =
        AccessTools.FieldRefAccess<PlayerAvatar, string>("steamID");

    private static readonly LevelSummaryTracker Tracker = new();
    private static ConfigEntry<bool>? _enabled;
    private static float _levelStartSeconds;
    private static string? _lastEnemyDamagePlayer;
    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniEndScreenSummary", "Enabled", true, "Track reliable end-of-level summary stats.");
        _levelStartSeconds = Time.time;

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniEndScreenSummaryPlugin).Assembly);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded.");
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

    internal static void LogSummary()
    {
        if (_enabled?.Value != true)
        {
            return;
        }

        var summary = Tracker.BuildSummary(Time.time - _levelStartSeconds);
        InfiniCorePlugin.SharedLogger.Info(PluginName, LevelSummaryFormatter.FormatPlainText(summary).TrimEnd());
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
}
