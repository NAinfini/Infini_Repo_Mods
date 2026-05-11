using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniSafeZoneProtection;

[HarmonyPatch(typeof(PlayerHealth), "HurtOther")]
internal static class PlayerHealthHurtOtherPatch
{
    private static bool Prefix(PlayerHealth __instance)
    {
        try
        {
            return InfiniSafeZoneProtectionPlugin.ShouldAllowPlayerDamage(__instance);
        }
        catch (Exception ex)
        {
            InfiniSafeZoneProtectionPlugin.Log.Error("PlayerHealth.HurtOther patch failed", ex);
            return true;
        }
    }
}
