using System;
using HarmonyLib;

namespace InfiniReviveHead;

[HarmonyPatch(typeof(RunManager), "ChangeLevel")]
internal static class RunManagerChangeLevelPatch
{
    private static void Prefix()
    {
        try
        {
            InfiniReviveHeadPlugin.ClearRevivedHeads();
        }
        catch (Exception ex)
        {
            InfiniReviveHeadPlugin.Log.Error("RunManager.ChangeLevel patch failed", ex);
        }
    }
}
