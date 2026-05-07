using HarmonyLib;

namespace InfiniPingSystem;

[HarmonyPatch(typeof(ItemEquippable), "SendPing")]
internal static class ItemEquippableSendPingPatch
{
    private static void Prefix(ref float amount, ref float frequency, ref float time)
    {
        InfiniPingSystemPlugin.ResolveItemPing(ref amount, ref frequency, ref time);
    }
}
