using BepInEx;
using BepInEx.Configuration;
using InfiniCore;
using REPOSuite.Core.Inventory;

namespace InfiniInventoryCarryQol;

[BepInDependency(InfiniCorePlugin.PluginGuid)]
[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class InfiniInventoryCarryQolPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "nainf.infini.inventorycarryqol";
    public const string PluginName = "InfiniInventoryCarryQol";
    public const string PluginVersion = "0.1.0";

    private void Awake()
    {
        var enabled = Config.Bind("InfiniInventoryCarryQol", "Enabled", false, "Reserved until inventory sync patches are verified.");
        var slots = Config.Bind("InfiniInventoryCarryQol", "ConfiguredSlots", 3, "Desired inventory slots once live slot sync is implemented.");
        var allowHeadInventory = Config.Bind("InfiniInventoryCarryQol", "AllowHeadInventory", false, "Desired death-head inventory support once live sync is implemented.");

        var policy = new InventoryCarryPolicy(enabled.Value, slots.Value, allowHeadInventory.Value);
        InfiniCorePlugin.SharedLogger.Warning(
            PluginName,
            $"Inventory runtime patching is disabled. Policy preview: slots={policy.ResolveSlotCount(3)}, headInventory={policy.CanStoreDeathHead()}.");
    }
}
