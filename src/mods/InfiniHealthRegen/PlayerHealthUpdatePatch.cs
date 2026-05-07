using HarmonyLib;
using UnityEngine;

namespace InfiniHealthRegen;

[HarmonyPatch(typeof(PlayerHealth), "Update")]
internal static class PlayerHealthUpdatePatch
{
    private static void Postfix(PlayerHealth __instance)
    {
        InfiniHealthRegenPlugin.Tick(__instance, Time.deltaTime);
    }
}
