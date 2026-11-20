using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Threading;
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
            WatchRoomConnection();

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
            WatchRoomConnection();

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

        public void LeaveRoom()
        {
            try
            {
                LeaveCurrentRoom();
            }
            catch (Exception)
            {
                // TODO: Log this error with log4net (Phase A4).
            }
        }

        public StartMatchStatus StartMatch(MatchSettings settings)
        {
            // TODO: Start the match when Match and MatchRegistry exist (Phase B, rules 1.1 to 1.3).
            throw new NotImplementedException();
        }

        public void ReportMatchScreenReady()
        {
            // TODO: Mark the caller's match screen as ready (Phase B, rule 1.3).
        }

        public void SelectCard(string cardRoot)
        {
            // TODO: Select the card in the caller's hand and notify the others (Phase B, rule 4.2).
        }

        public void ClearSelection()
        {
            // TODO: Clear the caller's selection and notify the others (Phase B, rule 4.2).
        }

        private void WatchRoomConnection()
        {
            IContextChannel channel = OperationContext.Current.Channel;
            channel.Faulted += RoomChannel_Closed;
            channel.Closed += RoomChannel_Closed;
        }

        private void RoomChannel_Closed(object sender, EventArgs e)
        {
            LeaveRoom();
        }

        private void LeaveCurrentRoom()
        {
            LoggedInPlayer leavingPlayer = Interlocked.Exchange(ref roomPlayer, null);

            if (leavingPlayer == null)
            {
                return;
            }

            List<LoggedInPlayer> remainingPlayers = LobbyRegistry.LeaveLobby(
                leavingPlayer.ProfileId,
                out bool isLobbyClosed);
            RoomCallbackRegistry.Remove(leavingPlayer.ProfileId);
            NotifyRoomOfDeparture(remainingPlayers, leavingPlayer.Username, isLobbyClosed);

            // TODO: Replace the console output with Serilog (standard 11).
            Console.WriteLine("{0} left their room", leavingPlayer.Username);
        }

        private static void NotifyRoomOfDeparture(
            List<LoggedInPlayer> remainingPlayers,
            string leavingUsername,
            bool isLobbyClosed)
        {
            if (isLobbyClosed)
            {
                RoomCallbackRegistry.Notify(remainingPlayers, callback => callback.NotifyRoomClosed());
            }
            else
            {
                RoomCallbackRegistry.Notify(remainingPlayers, callback => callback.NotifyPlayerLeft(leavingUsername));
            }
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