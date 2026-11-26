using System.Collections.Generic;
using System.Linq;
using SushiGo.Logic.Accounts;
using SushiGo.Logic.Matches;

namespace SushiGo.Logic.Lobbies
{
    public class Lobby
    {
        private readonly List<Player> players = new List<Player>();

        public Lobby(string code, Player host)
        {
            Code = code;
            HostProfileId = host.ProfileId;
            MaxPlayers = GameRules.DefaultPlayersPerRoom;
            TotalRounds = GameRules.DefaultRoundsPerMatch;
            TurnTimeSeconds = GameRules.DefaultTurnTimeSeconds;
            players.Add(host);
        }

        public string Code { get; }

        public int HostProfileId { get; }

        public int MaxPlayers { get; private set; }

        public int TotalRounds { get; private set; }

        public int TurnTimeSeconds { get; private set; }

        public IReadOnlyList<Player> Players => players;

        public bool IsFull => players.Count >= MaxPlayers;

        public bool IsMatchStarted { get; private set; }

        public bool HasPlayer(int profileId)
        {
            return players.Any(player => player.ProfileId == profileId);
        }

        public void AddPlayer(Player player)
        {
            players.Add(player);
        }

        public void RemovePlayer(int profileId)
        {
            players.RemoveAll(player => player.ProfileId == profileId);
        }

        public void StartMatch(MatchOptions options)
        {
            TotalRounds = options.TotalRounds;
            TurnTimeSeconds = options.TurnTimeSeconds;
            IsMatchStarted = true;
        }

        public void EndMatch()
        {
            IsMatchStarted = false;
        }
    }
}