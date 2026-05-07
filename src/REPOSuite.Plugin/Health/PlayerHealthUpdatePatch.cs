using HarmonyLib;
using UnityEngine;

namespace REPOSuite.Plugin.Health;

[HarmonyPatch(typeof(PlayerHealth), "Update")]
internal static class PlayerHealthUpdatePatch
{
    private static void Postfix(PlayerHealth __instance)
    {
        HealthRegenModule.Instance?.Tick(__instance, Time.deltaTime);
    }
}
