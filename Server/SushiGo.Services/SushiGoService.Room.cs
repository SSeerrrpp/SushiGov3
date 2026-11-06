using System;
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
                return new CreateRoomResult { Status = CreateRoomStatus.AlreadyInRoom };
            }

            roomPlayer = player;

            // TODO: Replace the console output with Serilog (standard 11).
            Console.WriteLine("{0} created room {1}", player.Username, lobby.Code);

            return new CreateRoomResult
            {
                Status = CreateRoomStatus.Success,
                RoomCode = lobby.Code
            };
        }

        // TODO: Add the try/catch fault boundary and TryJoinRoom with Serilog logging (standard 15.5).
        public JoinRoomStatus JoinRoom(Guid sessionToken, string roomCode)
        {
            LoggedInPlayer player = GetSessionPlayer(sessionToken);

            if (!IsValidRoomCode(roomCode))
            {
                return JoinRoomStatus.RoomNotFound;
            }

            string normalizedCode = roomCode.Trim().ToUpperInvariant();
            JoinLobbyStatus joinStatus = LobbyRegistry.JoinLobby(player, normalizedCode);

            if (joinStatus == JoinLobbyStatus.Success)
            {
                roomPlayer = player;

                // TODO: Replace the console output with Serilog (standard 11).
                Console.WriteLine("{0} joined room {1}", player.Username, normalizedCode);

                // TODO: Notify the players already in the lobby through IRoomServiceCallback.
            }

            return ToJoinRoomStatus(joinStatus);
        }

        // TODO: Catch and log every exception, because a one-way operation cannot return a fault (standard 15.5).
        public void LeaveRoom()
        {
            if (roomPlayer == null)
            {
                return;
            }

            LobbyRegistry.LeaveLobby(roomPlayer.ProfileId);

            // TODO: Replace the console output with Serilog (standard 11).
            Console.WriteLine("{0} left their room", roomPlayer.Username);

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

        private static bool IsValidRoomCode(string roomCode)
        {
            return roomCode != null && roomCode.Trim().Length == GameRules.RoomCodeLength;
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