using HarmonyLib;

namespace InfiniLateJoin;

[HarmonyPatch(typeof(GameDirector), "SetStart")]
internal static class GameDirectorSetStartPatch
{
    private static void Postfix()
    {
        InfiniLateJoinPlugin.HandleGameDirectorStarted();
    }
}
