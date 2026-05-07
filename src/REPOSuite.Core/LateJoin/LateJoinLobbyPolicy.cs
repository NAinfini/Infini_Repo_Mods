namespace REPOSuite.Core.LateJoin;

public sealed class LateJoinLobbyPolicy
{
    public LateJoinLobbyPolicy(bool allowInTruck, bool allowInShop, bool allowInLevel, bool allowInArena)
    {
        AllowInTruck = allowInTruck;
        AllowInShop = allowInShop;
        AllowInLevel = allowInLevel;
        AllowInArena = allowInArena;
    }

    public bool AllowInTruck { get; }

    public bool AllowInShop { get; }

    public bool AllowInLevel { get; }

    public bool AllowInArena { get; }

    public bool ShouldOpenRoom(LateJoinSceneKind sceneKind, bool levelFailed)
    {
        if (sceneKind == LateJoinSceneKind.LobbyMenu)
        {
            return true;
        }

        if (levelFailed && sceneKind != LateJoinSceneKind.Arena)
        {
            return false;
        }

        return sceneKind switch
        {
            LateJoinSceneKind.Truck => AllowInTruck,
            LateJoinSceneKind.Shop => AllowInShop,
            LateJoinSceneKind.Level => AllowInLevel,
            LateJoinSceneKind.Arena => AllowInArena,
            _ => false
        };
    }
}
