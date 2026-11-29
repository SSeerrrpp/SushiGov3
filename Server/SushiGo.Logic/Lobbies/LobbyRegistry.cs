using System;
using System.Collections.Generic;
using System.Linq;
using SushiGo.Logic.Accounts;
using SushiGo.Logic.Matches;

namespace SushiGo.Logic.Lobbies
{
    public static class LobbyRegistry
    {
        private static readonly Dictionary<string, Lobby> lobbies = new Dictionary<string, Lobby>();

        private static readonly object lobbiesLock = new object();

        public static bool TryCreateLobby(Player host, out Lobby lobby)
        {
            lock (lobbiesLock)
            {
                if (FindLobbyOf(host.ProfileId) != null)
                {
                    lobby = null;
                    return false;
                }

                string code = GenerateUnusedCode();
                lobby = new Lobby(code, host);
                lobbies.Add(code, lobby);
                return true;
            }
        }

        public static JoinLobbyStatus JoinLobby(
            Player player,
            string code,
            out List<Player> lobbyPlayers)
        {
            lock (lobbiesLock)
            {
                lobbyPlayers = new List<Player>();
                lobbies.TryGetValue(code, out Lobby lobby);
                JoinLobbyStatus joinStatus = CheckJoin(player, lobby);

                if (joinStatus == JoinLobbyStatus.Success)
                {
                    lobby.AddPlayer(player);
                    lobbyPlayers = new List<Player>(lobby.Players);
                }

                return joinStatus;
            }
        }

        public static StartLobbyMatchStatus StartMatch(
            int profileId,
            MatchOptions options,
            Random random,
            out Match match)
        {
            lock (lobbiesLock)
            {
                match = null;
                Lobby lobby = FindLobbyOf(profileId);
                StartLobbyMatchStatus startStatus = CheckMatchStart(lobby, profileId, options);

                if (startStatus != StartLobbyMatchStatus.Success)
                {
                    return startStatus;
                }

                Match newMatch = new Match(lobby.Code, lobby.Players, options, random);

                if (!MatchRegistry.TryAdd(lobby.Code, newMatch))
                {
                    return StartLobbyMatchStatus.MatchInProgress;
                }

                lobby.StartMatch(options);
                match = newMatch;
                return StartLobbyMatchStatus.Success;
            }
        }

        public static List<Player> LeaveLobby(int profileId, out bool isLobbyClosed)
        {
            lock (lobbiesLock)
            {
                isLobbyClosed = false;
                Lobby playerLobby = FindLobbyOf(profileId);

                if (playerLobby == null)
                {
                    return new List<Player>();
                }

                if (playerLobby.HostProfileId == profileId && !playerLobby.IsMatchStarted)
                {
                    lobbies.Remove(playerLobby.Code);
                    isLobbyClosed = true;
                }
                else
                {
                    playerLobby.RemovePlayer(profileId);
                }

                return playerLobby.Players.Where(lobbyPlayer => lobbyPlayer.ProfileId != profileId).ToList();
            }
        }

        public static void EndMatch(string code)
        {
            lock (lobbiesLock)
            {
                MatchRegistry.Remove(code);

                if (!lobbies.TryGetValue(code, out Lobby lobby))
                {
                    return;
                }

                if (lobby.HasPlayer(lobby.HostProfileId))
                {
                    lobby.EndMatch();
                }
                else
                {
                    lobbies.Remove(code);
                }
            }
        }

        public static string FindLobbyCode(int profileId)
        {
            lock (lobbiesLock)
            {
                return FindLobbyOf(profileId)?.Code;
            }
        }

        public static List<Player> FindLobbyPlayers(int profileId)
        {
            lock(lobbiesLock)
            {
                List<Player> lobbyPlayers = new List<Player>();
                Lobby lobby = FindLobbyOf(profileId);

                if(lobby != null)
                {
                    lobbyPlayers.AddRange(lobby.Players);
                }

                return lobbyPlayers;
            }
        }

        public static bool IsJoinable(string code)
        {
            lock (lobbiesLock)
            {
                return lobbies.TryGetValue(code, out Lobby lobby) && !lobby.IsMatchStarted && !lobby.IsFull;
            }
        }

        private static JoinLobbyStatus CheckJoin(Player player, Lobby lobby)
        {
            if (FindLobbyOf(player.ProfileId) != null)
            {
                return JoinLobbyStatus.AlreadyInLobby;
            }

            if (lobby == null)
            {
                return JoinLobbyStatus.LobbyNotFound;
            }

            if (lobby.IsMatchStarted)
            {
                return JoinLobbyStatus.MatchInProgress;
            }

            return lobby.IsFull ? JoinLobbyStatus.LobbyFull : JoinLobbyStatus.Success;
        }

        private static StartLobbyMatchStatus CheckMatchStart(Lobby lobby, int profileId, MatchOptions options)
        {
            if (lobby == null || lobby.HostProfileId != profileId)
            {
                return StartLobbyMatchStatus.NotHost;
            }

            if (lobby.IsMatchStarted)
            {
                return StartLobbyMatchStatus.MatchInProgress;
            }

            if (lobby.Players.Count < GameRules.MinPlayersPerRoom)
            {
                return StartLobbyMatchStatus.NotEnoughPlayers;
            }

            return options.IsWithinRules ? StartLobbyMatchStatus.Success : StartLobbyMatchStatus.InvalidSettings;
        }

        private static Lobby FindLobbyOf(int profileId)
        {
            return lobbies.Values.FirstOrDefault(openLobby => openLobby.HasPlayer(profileId));
        }

        private static string GenerateUnusedCode()
        {
            string code = RoomCodeGenerator.GenerateCode();

            while (lobbies.ContainsKey(code))
            {
                code = RoomCodeGenerator.GenerateCode();
            }

            return code;
        }
    }
}