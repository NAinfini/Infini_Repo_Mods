using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using InfiniCore;

namespace InfiniShrinkCart;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniShrinkCartPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.shrinkcart";
    public const string PluginName = "InfiniShrinkCart";
    public const string PluginVersion = "0.1.0";

    private static ConfigEntry<bool>? _enabled;
    private static ConfigEntry<bool>? _cartGuard;
    private static bool _loggedGuard;
    private Harmony? _harmony;

    private void Awake()
    {
        _enabled = Config.Bind("InfiniShrinkCart", "Enabled", true, "Enable verified Shrink Cart behavior.");
        _cartGuard = Config.Bind("InfiniShrinkCart", "CartGuard", true, "Prevent valuable value loss while inside a C.A.R.T.");

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(InfiniShrinkCartPlugin).Assembly);
        InfiniCorePlugin.SharedLogger.Info(PluginName, $"{PluginName} loaded. Cart Guard is active; smooth scaling is pending a verified transform path.");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    internal static bool ShouldAllowValueLoss(PhysGrabObjectImpactDetector impactDetector)
    {
        if (_enabled?.Value != true || _cartGuard?.Value != true || impactDetector is null)
        {
            return true;
        }

        if (!impactDetector.isValuable || !impactDetector.inCart)
        {
            return true;
        }

        if (!_loggedGuard)
        {
            InfiniCorePlugin.SharedLogger.Info(PluginName, "Blocked valuable value loss while item was inside C.A.R.T.");
            _loggedGuard = true;
        }

        return false;
    }
}
