using HarmonyLib;

namespace REPOSuite.Plugin.SafeZones;

[HarmonyPatch(typeof(PlayerHealth), "Hurt")]
internal static class PlayerHealthHurtPatch
{
    private static bool Prefix(PlayerHealth __instance)
    {
        return SafeZoneProtectionModule.Instance?.ShouldAllowPlayerDamage(__instance) != false;
    }
}
