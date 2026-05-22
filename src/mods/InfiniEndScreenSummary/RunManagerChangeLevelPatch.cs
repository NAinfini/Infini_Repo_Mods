using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(RunManager), "ChangeLevel")]
internal static class RunManagerChangeLevelPatch
{
    private static void Prefix(bool _completedLevel, bool _levelFailed)
    {
        try
        {
            InfiniEndScreenSummaryPlugin.OnLevelChanging(_completedLevel, _levelFailed);
        }
        catch (Exception ex)
        {
            InfiniEndScreenSummaryPlugin.Log.Error("RunManagerChangeLevelPatch Prefix patch failed", ex);
        }
    }

    private static void Postfix()
    {
        try
        {
            InfiniEndScreenSummaryPlugin.ResetLevel();
        }
        catch (Exception ex)
        {
            InfiniEndScreenSummaryPlugin.Log.Error("RunManagerChangeLevelPatch Postfix patch failed", ex);
        }
    }
}
