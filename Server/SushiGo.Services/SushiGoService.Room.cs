using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using SushiGo.Logic;
using SushiGo.Services.Contracts;

namespace SushiGo.Services
{
    public partial class SushiGoService : IRoomService
    {
        private LoggedInPlayer roomPlayer;

        // TODO: Add the try/catch fault boundary and TryCreateRoom with Serilog logging (standard 15.5).
        public CreateRoomResult CreateRoom(Guid sessionToken)
        {
            LoggedInPlayer player = GetSessionPlayer(sessionToken);

            if (!LobbyRegistry.TryCreateLobby(player, out Lobby lobby))
            {
                return new CreateRoomResult
                {
                    Status = CreateRoomStatus.AlreadyInRoom,
                    Players = new List<RoomPlayer>()
                };
            }

            roomPlayer = player;
            RoomCallbackRegistry.Register(player.ProfileId, GetCallerCallback());

            // TODO: Replace the console output with Serilog (standard 11).
            Console.WriteLine("{0} created room {1}", player.Username, lobby.Code);

            return new CreateRoomResult
            {
                Status = CreateRoomStatus.Success,
                RoomCode = lobby.Code,
                Players = new List<RoomPlayer> { ToRoomPlayer(player) }
            };
        }

        // TODO: Add the try/catch fault boundary and TryJoinRoom with Serilog logging (standard 15.5).
        public JoinRoomResult JoinRoom(Guid sessionToken, string roomCode)
        {
            LoggedInPlayer player = GetSessionPlayer(sessionToken);

            if (!IsValidRoomCode(roomCode))
            {
                return CreateFailedJoinResult(JoinRoomStatus.RoomNotFound);
            }

            string normalizedCode = roomCode.Trim().ToUpperInvariant();
            JoinLobbyStatus joinStatus = LobbyRegistry.JoinLobby(
                player,
                normalizedCode,
                out List<LoggedInPlayer> lobbyPlayers);

            if (joinStatus != JoinLobbyStatus.Success)
            {
                return CreateFailedJoinResult(ToJoinRoomStatus(joinStatus));
            }

            roomPlayer = player;
            RoomCallbackRegistry.Register(player.ProfileId, GetCallerCallback());

            // TODO: Replace the console output with Serilog (standard 11).
            Console.WriteLine("{0} joined room {1}", player.Username, normalizedCode);

            RoomPlayer joinedPlayer = ToRoomPlayer(player);

            RoomCallbackRegistry.Notify(
                lobbyPlayers.Where(lobbyPlayer => lobbyPlayer.ProfileId != player.ProfileId),
                callback => callback.NotifyPlayerJoined(joinedPlayer));

            return new JoinRoomResult
            {
                Status = JoinRoomStatus.Success,
                Players = lobbyPlayers.Select(ToRoomPlayer).ToList()
            };
        }

        // TODO: Catch and log every exception, because a one-way operation cannot return a fault (standard 15.5).
        public void LeaveRoom()
        {
            if (roomPlayer == null)
            {
                return;
            }

            string leavingUsername = roomPlayer.Username;
            List<LoggedInPlayer> remainingPlayers = LobbyRegistry.LeaveLobby(
                roomPlayer.ProfileId,
                out bool isLobbyClosed);
            RoomCallbackRegistry.Remove(roomPlayer.ProfileId);

            if (isLobbyClosed)
            {
                RoomCallbackRegistry.Notify(remainingPlayers, callback => callback.NotifyRoomClosed());
            }
            else
            {
                RoomCallbackRegistry.Notify(remainingPlayers, callback => callback.NotifyPlayerLeft(leavingUsername));
            }

            // TODO: Replace the console output with Serilog (standard 11).
            Console.WriteLine("{0} left their room", leavingUsername);

            roomPlayer = null;
        }

        private static LoggedInPlayer GetSessionPlayer(Guid sessionToken)
        {
            if (!SessionRegistry.TryGetPlayer(sessionToken, out LoggedInPlayer player))
            {
                throw FaultFactory.Create(ServiceErrorCode.SessionExpired);
            }

            return player;
        }

        private static IRoomServiceCallback GetCallerCallback()
        {
            return OperationContext.Current.GetCallbackChannel<IRoomServiceCallback>();
        }

        private static bool IsValidRoomCode(string roomCode)
        {
            return roomCode != null && roomCode.Trim().Length == GameRules.RoomCodeLength;
        }

        private static JoinRoomResult CreateFailedJoinResult(JoinRoomStatus status)
        {
            return new JoinRoomResult
            {
                Status = status,
                Players = new List<RoomPlayer>()
            };
        }

        private static RoomPlayer ToRoomPlayer(LoggedInPlayer player)
        {
            return new RoomPlayer
            {
                Username = player.Username,
                FavoriteColor = player.FavoriteColor,
                AvatarId = player.AvatarId
            };
        }

        private static JoinRoomStatus ToJoinRoomStatus(JoinLobbyStatus joinStatus)
        {
            switch (joinStatus)
            {
                case JoinLobbyStatus.Success:
                    return JoinRoomStatus.Success;
                case JoinLobbyStatus.LobbyNotFound:
                    return JoinRoomStatus.RoomNotFound;
                case JoinLobbyStatus.LobbyFull:
                    return JoinRoomStatus.RoomFull;
                case JoinLobbyStatus.AlreadyInLobby:
                    return JoinRoomStatus.AlreadyInRoom;
                default:
                    throw new ArgumentOutOfRangeException(nameof(joinStatus));
            }
        }
    }
}