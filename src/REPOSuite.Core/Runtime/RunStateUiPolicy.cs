namespace REPOSuite.Core.Runtime;

public static class RunStateUiPolicy
{
    public static bool ShouldShowObjectiveHud(bool isLobbyMenu, bool isLobby, bool isShop, bool isLevel, bool isArena)
    {
        return isLobby || isShop || isLevel || isArena;
    }

    public static bool ShouldRunPlayerGameplayHooks(bool isLobbyMenu, bool isLobby, bool isShop, bool isLevel, bool isArena)
    {
        return isLobby || isShop || isLevel || isArena;
    }

    public static bool ShouldLogEndScreenSummary(bool completedLevel, bool levelFailed, bool isLobbyMenu, bool isLobby, bool isShop, bool isLevel, bool isArena)
    {
        if (!completedLevel && !levelFailed)
        {
            return false;
        }

        return isLobby || isShop || isLevel || isArena;
    }
}
