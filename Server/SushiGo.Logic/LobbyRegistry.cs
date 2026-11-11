using System.Collections.Generic;
using System.Linq;

namespace SushiGo.Logic
{
    public static class LobbyRegistry
    {
        private static readonly Dictionary<string, Lobby> lobbies = new Dictionary<string, Lobby>();

        private static readonly object lobbiesLock = new object();

        public static bool TryCreateLobby(LoggedInPlayer host, out Lobby lobby)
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
            LoggedInPlayer player,
            string code,
            out List<LoggedInPlayer> lobbyPlayers)
        {
            lock (lobbiesLock)
            {
                lobbyPlayers = new List<LoggedInPlayer>();

                if (FindLobbyOf(player.ProfileId) != null)
                {
                    return JoinLobbyStatus.AlreadyInLobby;
                }

                if (!lobbies.TryGetValue(code, out Lobby lobby))
                {
                    return JoinLobbyStatus.LobbyNotFound;
                }

                if (lobby.IsFull)
                {
                    return JoinLobbyStatus.LobbyFull;
                }

                lobby.AddPlayer(player);
                lobbyPlayers = new List<LoggedInPlayer>(lobby.Players);
                return JoinLobbyStatus.Success;
            }
        }

        public static List<LoggedInPlayer> LeaveLobby(int profileId, out bool isLobbyClosed)
        {
            lock (lobbiesLock)
            {
                isLobbyClosed = false;
                Lobby playerLobby = FindLobbyOf(profileId);

                if (playerLobby == null)
                {
                    return new List<LoggedInPlayer>();
                }

                if (playerLobby.HostProfileId == profileId)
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