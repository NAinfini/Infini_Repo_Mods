using HarmonyLib;

namespace InfiniSpectatorTools;

[HarmonyPatch(typeof(SpectateNameUI), "SetName")]
internal static class SpectateNameUISetNamePatch
{
    private static void Prefix(ref string name)
    {
        name = InfiniSpectatorToolsPlugin.ResolveSpectatorName(name);
    }
}
