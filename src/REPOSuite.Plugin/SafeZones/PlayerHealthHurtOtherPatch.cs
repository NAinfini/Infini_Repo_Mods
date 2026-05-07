using HarmonyLib;

namespace REPOSuite.Plugin.SafeZones;

[HarmonyPatch(typeof(PlayerHealth), "HurtOther")]
internal static class PlayerHealthHurtOtherPatch
{
    private static bool Prefix(PlayerHealth __instance)
    {
        return SafeZoneProtectionModule.Instance?.ShouldAllowPlayerDamage(__instance) != false;
    }
}
