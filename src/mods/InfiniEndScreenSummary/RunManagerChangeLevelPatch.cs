using HarmonyLib;

namespace InfiniEndScreenSummary;

[HarmonyPatch(typeof(RunManager), "ChangeLevel")]
internal static class RunManagerChangeLevelPatch
{
    private static void Prefix(bool _completedLevel, bool _levelFailed)
    {
        if (_completedLevel || _levelFailed)
        {
            InfiniEndScreenSummaryPlugin.LogSummary();
        }
    }

    private static void Postfix()
    {
        InfiniEndScreenSummaryPlugin.ResetLevel();
    }
}
