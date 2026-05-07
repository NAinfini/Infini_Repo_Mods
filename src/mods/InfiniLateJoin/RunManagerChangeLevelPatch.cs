using HarmonyLib;

namespace InfiniLateJoin;

[HarmonyPatch(typeof(RunManager), "ChangeLevel")]
internal static class RunManagerChangeLevelPatch
{
    private static void Prefix()
    {
        InfiniLateJoinPlugin.MarkLevelTransitionStarting();
    }

    private static void Postfix(bool _levelFailed)
    {
        InfiniLateJoinPlugin.HandleLevelChanged(_levelFailed);
    }
}
