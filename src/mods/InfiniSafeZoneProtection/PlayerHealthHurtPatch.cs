using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniSafeZoneProtection;

[HarmonyPatch(typeof(PlayerHealth), "Hurt")]
internal static class PlayerHealthHurtPatch
{
    private static bool Prefix(PlayerHealth __instance)
    {
        try
        {
            return InfiniSafeZoneProtectionPlugin.ShouldAllowPlayerDamage(__instance);
        }
        catch (Exception ex)
        {
            InfiniSafeZoneProtectionPlugin.Log.Error("PlayerHealth.Hurt patch failed", ex);
            return true;
        }
    }
}
