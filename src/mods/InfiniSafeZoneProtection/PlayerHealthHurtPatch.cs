using HarmonyLib;

namespace InfiniSafeZoneProtection;

[HarmonyPatch(typeof(PlayerHealth), "Hurt")]
internal static class PlayerHealthHurtPatch
{
    private static bool Prefix(PlayerHealth __instance)
    {
        return InfiniSafeZoneProtectionPlugin.ShouldAllowPlayerDamage(__instance);
    }
}
