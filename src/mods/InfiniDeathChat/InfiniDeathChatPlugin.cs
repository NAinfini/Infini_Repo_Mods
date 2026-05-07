using BepInEx;
using BepInEx.Configuration;
using InfiniCore;

namespace InfiniDeathChat;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniDeathChatPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.deathchat";
    public const string PluginName = "InfiniDeathChat";
    public const string PluginVersion = "0.1.0";

    private void Awake()
    {
        Config.Bind("InfiniDeathChat", "Enabled", true, "Enable verified death chat behavior.");
        Config.Bind("InfiniDeathChat", "AllowDeadVoice", false, "Reserved until Photon Voice routing for dead players is verified.");
        InfiniCorePlugin.SharedLogger.Info(
            PluginName,
            "R.E.P.O. 0.4 already permits text chat for disabled players through ChatManager; voice routing is intentionally not patched yet.");
    }
}
