using Photon.Pun;

namespace InfiniCore;

/// <summary>
/// Safe wrappers around <c>SemiFunc</c> scene-state queries and Photon networking properties.
/// Every method catches exceptions so a single bad call never crashes the caller.
/// </summary>
public static class GameState
{
    private static InfiniLog? _log;
    private static InfiniLog Log => _log ??= InfiniCorePlugin.CreateLog("GameState");

    /// <summary>Whether the local client is connected to the Photon network.</summary>
    public static bool IsConnected => PhotonNetwork.IsConnected;

    /// <summary>Whether the local client has joined a Photon room.</summary>
    public static bool InRoom => PhotonNetwork.InRoom;

    /// <summary>Whether the local client is the Photon master (host).</summary>
    public static bool IsMasterClient => PhotonNetwork.IsMasterClient;

    /// <summary>Number of players in the current room, or 0 if not in a room.</summary>
    public static int PlayerCount => PhotonNetwork.CurrentRoom?.PlayerCount ?? 0;

    /// <summary>Returns <c>true</c> if the game is on the lobby menu screen.</summary>
    public static bool IsInLobbyMenu()
    {
        try { return SemiFunc.RunIsLobbyMenu(); }
        catch (System.Exception ex)
        {
            Log.Error("IsInLobbyMenu check failed", ex);
            return false;
        }
    }

    /// <summary>Returns <c>true</c> if the game is in the pre-run lobby.</summary>
    public static bool IsInLobby()
    {
        try { return SemiFunc.RunIsLobby(); }
        catch (System.Exception ex)
        {
            Log.Error("IsInLobby check failed", ex);
            return false;
        }
    }

    /// <summary>Returns <c>true</c> if the game is in the shop phase.</summary>
    public static bool IsInShop()
    {
        try { return SemiFunc.RunIsShop(); }
        catch (System.Exception ex)
        {
            Log.Error("IsInShop check failed", ex);
            return false;
        }
    }

    /// <summary>Returns <c>true</c> if the game is in a standard level.</summary>
    public static bool IsInLevel()
    {
        try { return SemiFunc.RunIsLevel(); }
        catch (System.Exception ex)
        {
            Log.Error("IsInLevel check failed", ex);
            return false;
        }
    }

    /// <summary>Returns <c>true</c> if the game is in an arena encounter.</summary>
    public static bool IsInArena()
    {
        try { return SemiFunc.RunIsArena(); }
        catch (System.Exception ex)
        {
            Log.Error("IsInArena check failed", ex);
            return false;
        }
    }

    /// <summary>Returns the name of the current level, or <c>"none"</c>/<c>"unknown"</c> if unavailable.</summary>
    public static string CurrentLevelName()
    {
        try
        {
            var run = RunManager.instance;
            return run?.levelCurrent != null ? run.levelCurrent.name : "none";
        }
        catch (System.Exception ex)
        {
            Log.Error("CurrentLevelName check failed", ex);
            return "unknown";
        }
    }
}
