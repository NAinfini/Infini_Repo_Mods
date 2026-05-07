using HarmonyLib;

namespace InfiniSafeZoneProtection;

[HarmonyPatch(typeof(PlayerHealth), "HurtOther")]
internal static class PlayerHealthHurtOtherPatch
{
    private static bool Prefix(PlayerHealth __instance)
    {
        return InfiniSafeZoneProtectionPlugin.ShouldAllowPlayerDamage(__instance);
    }
}
