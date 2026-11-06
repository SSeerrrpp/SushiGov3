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

        public static JoinLobbyStatus JoinLobby(LoggedInPlayer player, string code)
        {
            lock (lobbiesLock)
            {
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
                return JoinLobbyStatus.Success;
            }
        }

        public static void LeaveLobby(int profileId)
        {
            lock (lobbiesLock)
            {
                Lobby playerLobby = FindLobbyOf(profileId);

                if (playerLobby == null)
                {
                    return;
                }

                if (playerLobby.HostProfileId == profileId)
                {
                    lobbies.Remove(playerLobby.Code);
                    return;
                }

                playerLobby.RemovePlayer(profileId);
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