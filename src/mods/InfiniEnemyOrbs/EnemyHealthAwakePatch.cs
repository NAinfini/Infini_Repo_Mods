using System;
using HarmonyLib;
using InfiniCore;

namespace InfiniEnemyOrbs;

[HarmonyPatch(typeof(EnemyHealth), "Awake")]
internal static class EnemyHealthAwakePatch
{
    private static readonly AccessTools.FieldRef<EnemyHealth, int>? SpawnValuableMaxRef =
        SafeAccessTools.SafeFieldRef<EnemyHealth, int>("spawnValuableMax");

    private static void Postfix(EnemyHealth __instance)
    {
        try
        {
            if (!InfiniEnemyOrbsPlugin.IsEnabled) return;
            if (!SemiFunc.IsMasterClientOrSingleplayer()) return;
            if (SpawnValuableMaxRef == null)
            {
                InfiniEnemyOrbsPlugin.Log.WarnOnce("field_missing", "EnemyHealth.spawnValuableMax field not found — orb cap unchanged");
                return;
            }

            var original = SpawnValuableMaxRef(__instance);
            var newMax = InfiniEnemyOrbsPlugin.GetMaxOrbs();
            SpawnValuableMaxRef(__instance) = newMax;
            InfiniEnemyOrbsPlugin.Log.Debug($"Set spawnValuableMax {original} -> {newMax} on {__instance.name}");
        }
        catch (Exception ex)
        {
            InfiniEnemyOrbsPlugin.Log.Error("EnemyHealth.Awake patch failed", ex);
        }
    }
}
