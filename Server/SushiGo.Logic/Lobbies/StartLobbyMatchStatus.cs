namespace SushiGo.Logic.Lobbies
{
    public enum StartLobbyMatchStatus
    {
        Success = 0,

        NotHost = 1,

        NotEnoughPlayers = 2,

        InvalidSettings = 3,

        MatchInProgress = 4
    }
}
