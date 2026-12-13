using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.ServiceModel;
using System.Threading;
using SushiGo.Logic;
using SushiGo.Logic.Accounts;
using SushiGo.Logic.Lobbies;
using SushiGo.Logic.Matches;
using SushiGo.Logic.Chat;
using SushiGo.Services.Contracts;
using SushiGo.Services.Matches;
using SushiGo.Services.Rooms;
using System.Runtime.CompilerServices;

namespace SushiGo.Services
{
    public partial class SushiGoService : IRoomService
    {
        private readonly RoomInviter roomInviter = new RoomInviter();
        private readonly ChatMessageLimiter chatMessageLimiter = new ChatMessageLimiter();

        private Player roomPlayer;

        // TODO: Add the try/catch fault boundary and TryCreateRoom (standard 15.5).
        public CreateRoomResult CreateRoom(Guid sessionToken)
        {
            Player player = GetSessionPlayer(sessionToken);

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

            logger.Info($"Profile {player.ProfileId} created room {lobby.Code}");

            return new CreateRoomResult
            {
                Status = CreateRoomStatus.Success,
                RoomCode = lobby.Code,
                Players = new List<RoomPlayer> { RoomContractMapper.ToRoomPlayer(player) }
            };
        }

        // TODO: Add the try/catch fault boundary and TryJoinRoom (standard 15.5).
        public JoinRoomResult JoinRoom(Guid sessionToken, string roomCode)
        {
            Player player = GetSessionPlayer(sessionToken);

            if (!IsValidRoomCode(roomCode))
            {
                return CreateFailedJoinResult(JoinRoomStatus.RoomNotFound);
            }

            string normalizedCode = roomCode.Trim().ToUpperInvariant();
            JoinLobbyStatus joinStatus = LobbyRegistry.JoinLobby(
                player,
                normalizedCode,
                out List<Player> lobbyPlayers);

            if (joinStatus != JoinLobbyStatus.Success)
            {
                return CreateFailedJoinResult(RoomContractMapper.ToJoinRoomStatus(joinStatus));
            }

            roomPlayer = player;
            RoomCallbackRegistry.Register(player.ProfileId, GetCallerCallback());
            WatchRoomConnection();

            logger.Info($"Profile {player.ProfileId} joined room {normalizedCode}");

            RoomPlayer joinedPlayer = RoomContractMapper.ToRoomPlayer(player);

            RoomCallbackRegistry.Notify(
                lobbyPlayers.Where(lobbyPlayer => lobbyPlayer.ProfileId != player.ProfileId),
                callback => callback.NotifyPlayerJoined(joinedPlayer));

            return new JoinRoomResult
            {
                Status = JoinRoomStatus.Success,
                Players = lobbyPlayers.Select(RoomContractMapper.ToRoomPlayer).ToList()
            };
        }

        public void LeaveRoom()
        {
            try
            {
                LeaveCurrentRoom();
            }
            catch (Exception ex)
            {
                logger.Error("Could not remove a player from their room", ex);
            }
        }

        public StartMatchStatus StartMatch(MatchSettings settings)
        {
            try
            {
                return TryStartMatch(settings);
            }
            catch (FaultException<ServiceFault>)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.Error("Unexpected error while starting a match", ex);
                throw FaultFactory.Create(ServiceErrorCode.Unexpected);
            }
        }

        public InviteToRoomStatus InviteToRoom(string username)
        {
            try
            {
                return TryInviteToRoom(username);
            }
            catch (FaultException<ServiceFault>)
            {
                throw;
            }
            catch (DataException ex)
            {
                logger.Error("Database unavailable while inviting a friend to a room", ex);
                throw FaultFactory.Create(ServiceErrorCode.DatabaseUnavailable);
            }
            catch (Exception ex)
            {
                logger.Error("Unexpected error while inviting a friend to a room", ex);
                throw FaultFactory.Create(ServiceErrorCode.Unexpected);
            }
        }

        public void ReportMatchScreenReady()
        {
            try
            {
                TryRunOnCurrentMatch((flow, profileId) => flow.ReportScreenReady(profileId));
            }
            catch (Exception ex)
            {
                logger.Error("Could not report a match screen as ready", ex);
            }
        }

        public void SelectCard(string cardKey)
        {
            try
            {
                TryRunOnCurrentMatch((flow, profileId) => flow.SelectCard(profileId, cardKey));
            }
            catch (Exception ex)
            {
                logger.Error($"Could not select card {cardKey}", ex);
            }
        }

        public void ClearSelection()
        {
            try
            {
                TryRunOnCurrentMatch((flow, profileId) => flow.ClearSelection(profileId));
            }
            catch (Exception ex)
            {
                logger.Error("Could not clear a card selection", ex);
            }
        }

        public void SendChatMessage(string message)
        {
            try
            {
                RelayChatMessage(message);
            }
            catch (Exception ex)
            {
                logger.Error("Could not relay a chat message", ex);
            }
        }

        private StartMatchStatus TryStartMatch(MatchSettings settings)
        {
            Player host = roomPlayer;

            if (host == null)
            {
                return StartMatchStatus.NotHost;
            }

            if (settings == null)
            {
                return StartMatchStatus.InvalidSettings;
            }

            MatchOptions options = new MatchOptions(settings.TotalRounds, settings.TurnTimeSeconds);
            StartLobbyMatchStatus startStatus = LobbyRegistry.StartMatch(
                host.ProfileId,
                options,
                new Random(),
                out Match match);

            if (startStatus == StartLobbyMatchStatus.Success)
            {
                MatchFlow flow = new MatchFlow(match);
                MatchFlowRegistry.TryAdd(flow);
                MatchSetup setup = MatchContractMapper.ToMatchSetup(match);
                RoomCallbackRegistry.Notify(match.SeatedPlayers, callback => callback.NotifyMatchStarting(setup));
                flow.Start();
            }

            return RoomContractMapper.ToStartMatchStatus(startStatus);
        }

        private InviteToRoomStatus TryInviteToRoom(string username)
        {
            Player player = roomPlayer;

            return player == null ? InviteToRoomStatus.NotInRoom : roomInviter.Invite(player, username);
        }

        private void TryRunOnCurrentMatch(Action<MatchFlow, int> action)
        {
            Player player = roomPlayer;

            if (player != null && MatchFlowRegistry.TryFindByPlayer(player.ProfileId, out MatchFlow flow))
            {
                action(flow, player.ProfileId);
            }
        }

        private void RelayChatMessage(string message)
        {
            Player sender = roomPlayer;
            string trimmedMessage = message?.Trim();

            if (sender != null && IsChatMessageAllowed(sender, trimmedMessage))
            {
                List<Player> roomPlayers = LobbyRegistry.FindLobbyPlayers(sender.ProfileId);
                RoomCallbackRegistry.Notify(
                    roomPlayers,
                    callback => callback.NotifyChatMessage(sender.Username, trimmedMessage));
            }
        }

        private bool IsChatMessageAllowed(Player sender, string message)
        {
            bool isAllowed = ChatValidator.IsValidMessage(message)
                && chatMessageLimiter.AllowMessage(DateTime.UtcNow);

            if (!isAllowed)
            {
                logger.Warn($"Rejected a chat message from profile {sender.ProfileId}");
            }

            return isAllowed;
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
            Player leavingPlayer = Interlocked.Exchange(ref roomPlayer, null);

            if (leavingPlayer == null)
            {
                return;
            }

            List<Player> remainingPlayers = LobbyRegistry.LeaveLobby(
                leavingPlayer.ProfileId,
                out bool isLobbyClosed);
            RoomCallbackRegistry.Remove(leavingPlayer.ProfileId);

            if (MatchFlowRegistry.TryFindByPlayer(leavingPlayer.ProfileId, out MatchFlow flow))
            {
                flow.MarkAway(leavingPlayer.ProfileId);
            }

            RoomCallbackRegistry.NotifyDeparture(remainingPlayers, leavingPlayer.Username, isLobbyClosed);

            logger.Info($"Profile {leavingPlayer.ProfileId} left their room");
        }

        private static Player GetSessionPlayer(Guid sessionToken)
        {
            if (!SessionRegistry.TryGetPlayer(sessionToken, out Player player))
            {
                throw FaultFactory.Create(ServiceErrorCode.SessionExpired);
            }

            return player;
        }

        private static Player GetRegisteredPlayer(Guid sessionToken)
        {
            Player player = GetSessionPlayer(sessionToken);

            if (player.IsGuest)
            {
                throw FaultFactory.Create(ServiceErrorCode.GuestNotAllowed);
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
    }
}