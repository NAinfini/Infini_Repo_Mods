using BepInEx;
using REPOSuite.Core.Logging;

namespace InfiniCore;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniCorePlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.core";
    public const string PluginName = "InfiniCore";
    public const string PluginVersion = "0.1.0";

    private static readonly SuiteLogger SuiteLogger = new(SuiteLogLevel.Info, capacity: 200);

    public static SuiteLogger SharedLogger => SuiteLogger;

    private void Awake()
    {
        SuiteLogger.Info("InfiniCore", $"{PluginName} {PluginVersion} loaded.");
        Logger.LogInfo($"{PluginName} loaded.");
    }
}
