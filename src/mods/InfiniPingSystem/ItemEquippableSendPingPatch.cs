using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniPingSystem;

[HarmonyPatch(typeof(ItemEquippable), "SendPing")]
internal static class ItemEquippableSendPingPatch
{
    private static bool Prefix(ref float amount, ref float frequency, ref float time)
    {
        try
        {
            InfiniPingSystemPlugin.ResolveItemPing(ref amount, ref frequency, ref time);
            return true;
        }
        catch (Exception ex)
        {
            InfiniPingSystemPlugin.Log.Error("ItemEquippableSendPingPatch patch failed", ex);
            return true;
        }
    }
}
