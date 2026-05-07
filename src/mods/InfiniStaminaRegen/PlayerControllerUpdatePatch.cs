using HarmonyLib;
using UnityEngine;

namespace InfiniStaminaRegen;

[HarmonyPatch(typeof(PlayerController), "Update")]
internal static class PlayerControllerUpdatePatch
{
    private static void Postfix(PlayerController __instance)
    {
        InfiniStaminaRegenPlugin.Tick(__instance, Time.deltaTime);
    }
}
