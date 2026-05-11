using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;
using UnityEngine;

namespace InfiniReviveHead;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniReviveHeadPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.revivehead";
    public const string PluginName = "InfiniReviveHead";
    public const string PluginVersion = "0.1.0";

    internal static InfiniLog Log { get; private set; } = null!;

    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<bool>? _reviveInTruck;
    private static ConfigEntry<bool>? _reviveInExtraction;

    private static readonly AccessTools.FieldRef<PlayerDeathHead, RoomVolumeCheck>? RoomVolumeCheckRef =
        SafeAccessTools.SafeFieldRef<PlayerDeathHead, RoomVolumeCheck>("roomVolumeCheck");
    private static readonly AccessTools.FieldRef<RoomVolumeCheck, bool>? InTruckRef =
        SafeAccessTools.SafeFieldRef<RoomVolumeCheck, bool>("inTruck");
    private static readonly AccessTools.FieldRef<RoomVolumeCheck, bool>? InExtractionRef =
        SafeAccessTools.SafeFieldRef<RoomVolumeCheck, bool>("inExtractionPoint");

    private static readonly Dictionary<int, float> _revivedHeads = new();
    private const float ReviveCooldown = 2f;

    private void Awake()
    {
        Log = InfiniCorePlugin.CreateLog(PluginName);

        _enabled = Config.Bind("ReviveHead", "Enabled", true, "Enable reviving dead players when head reaches a zone.");
        _reviveInTruck = Config.Bind("ReviveHead", "ReviveInTruck", true, "Revive when head reaches the truck.");
        _reviveInExtraction = Config.Bind("ReviveHead", "ReviveInExtraction", true, "Revive when head reaches extraction.");

        Log.Config("Enabled", _enabled.Value);
        Log.Config("ReviveInTruck", _reviveInTruck.Value);
        Log.Config("ReviveInExtraction", _reviveInExtraction.Value);

        if (RoomVolumeCheckRef == null)
            Log.Error("Failed to resolve PlayerDeathHead.roomVolumeCheck — mod will not function");

        new Harmony(PluginGuid).PatchAll(typeof(InfiniReviveHeadPlugin).Assembly);
        Log.Lifecycle($"v{PluginVersion} loaded");
    }

    internal static void Tick(PlayerDeathHead head)
    {
        if (head == null) return;
        if (_enabled?.Value != true) return;
        if (!SemiFunc.IsMasterClientOrSingleplayer()) return;
        if (RoomVolumeCheckRef == null) return;

        var headId = head.GetInstanceID();
        if (_revivedHeads.TryGetValue(headId, out var lastReviveTime) &&
            Time.time - lastReviveTime < ReviveCooldown) return;

        var roomCheck = RoomVolumeCheckRef(head);
        if (roomCheck == null) return;

        var inTruck = InTruckRef != null && InTruckRef(roomCheck);
        var inExtraction = InExtractionRef != null && InExtractionRef(roomCheck);

        if (inTruck && _reviveInTruck?.Value != true) return;
        if (inExtraction && _reviveInExtraction?.Value != true) return;
        if (!inTruck && !inExtraction) return;

        var player = head.playerAvatar;
        if (player == null) return;

        _revivedHeads[headId] = Time.time;
        head.Revive();

        var zone = inTruck ? "truck" : "extraction";
        Log.Info($"Revived player at {zone}");
    }

    internal static void ClearRevivedHeads()
    {
        _revivedHeads.Clear();
    }
}

[HarmonyPatch(typeof(PlayerDeathHead), "Update")]
internal static class PlayerDeathHeadUpdatePatch
{
    private static void Postfix(PlayerDeathHead __instance)
    {
        try
        {
            InfiniReviveHeadPlugin.Tick(__instance);
        }
        catch (Exception ex)
        {
            InfiniReviveHeadPlugin.Log.Error("PlayerDeathHead.Update patch failed", ex);
        }
    }
}
