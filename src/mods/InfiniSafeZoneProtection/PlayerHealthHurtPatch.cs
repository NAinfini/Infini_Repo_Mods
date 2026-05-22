using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniSafeZoneProtection;

[HarmonyPatch(typeof(PlayerHealth), "Hurt")]
internal static class PlayerHealthHurtPatch
{
    private static bool Prefix(PlayerHealth __instance, out int __state)
    {
        __state = -1;
        try
        {
            return InfiniSafeZoneProtectionPlugin.BeforePlayerDamage(__instance, out __state);
        }
        catch (Exception ex)
        {
            InfiniSafeZoneProtectionPlugin.Log.Error("PlayerHealth.Hurt prefix failed", ex);
            return true;
        }
    }

    private static void Postfix(PlayerHealth __instance, int __state)
    {
        try
        {
            InfiniSafeZoneProtectionPlugin.AfterPlayerDamage(__instance, __state);
        }
        catch (Exception ex)
        {
            InfiniSafeZoneProtectionPlugin.Log.Error("PlayerHealth.Hurt postfix failed", ex);
        }
    }
}
