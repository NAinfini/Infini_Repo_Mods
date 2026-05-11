using BepInEx;
using BepInEx.Logging;
using UnityEngine.SceneManagement;

namespace InfiniCore;

/// <summary>
/// Core BepInEx plugin that bootstraps shared infrastructure for all Infini mods.
/// Initializes the logging system, runtime host, and HUD scene hooks.
/// </summary>
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniCorePlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.core";
    public const string PluginName = "InfiniCore";
    public const string PluginVersion = "0.1.0";

    internal static ManualLogSource Log { get; private set; } = null!;
    internal static InfiniLog CoreLog { get; private set; } = null!;

    /// <summary>
    /// Creates a tagged logger that prefixes all messages with <c>[tag]</c>.
    /// Call once in each mod's <c>Awake</c> and store the result.
    /// </summary>
    /// <param name="tag">Short identifier shown in log output (typically the mod name).</param>
    public static InfiniLog CreateLog(string tag) => new InfiniLog(Log, tag);

    private void Awake()
    {
        Log = Logger;
        CoreLog = new InfiniLog(Log, PluginName);
        InfiniRuntimeHost.Ensure();
        SceneManager.sceneLoaded += (scene, mode) => InfiniHud.OnSceneLoaded();
        CoreLog.Lifecycle($"v{PluginVersion} loaded");
    }
}
