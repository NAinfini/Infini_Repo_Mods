using HarmonyLib;
using UnityEngine;

namespace REPOSuite.Plugin.Stamina;

[HarmonyPatch(typeof(PlayerController), "Update")]
internal static class PlayerControllerUpdatePatch
{
    private static void Postfix(PlayerController __instance)
    {
        StaminaRegenModule.Instance?.Tick(__instance, Time.deltaTime);
    }
}
