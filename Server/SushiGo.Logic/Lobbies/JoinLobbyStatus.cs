namespace SushiGo.Logic.Lobbies
{
    public enum JoinLobbyStatus
    {
        Success = 0,

        LobbyNotFound = 1,

        LobbyFull = 2,

        AlreadyInLobby = 3,

        MatchInProgress = 4
    }
}