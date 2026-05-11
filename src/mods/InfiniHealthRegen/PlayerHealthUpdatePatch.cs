using System;
using HarmonyLib;
using UnityEngine;

namespace InfiniHealthRegen;

[HarmonyPatch(typeof(PlayerHealth), "Start")]
internal static class PlayerHealthStartPatch
{
    private static void Postfix(PlayerHealth __instance)
    {
        try
        {
            if (__instance == null) return;
            if (__instance.GetComponent<HealthRegenBehaviour>() != null) return;
            var behaviour = __instance.gameObject.AddComponent<HealthRegenBehaviour>();
            behaviour.PlayerHealth = __instance;
        }
        catch (Exception ex)
        {
            InfiniHealthRegenPlugin.Log.Error("PlayerHealth.Start patch failed", ex);
        }
    }
}
