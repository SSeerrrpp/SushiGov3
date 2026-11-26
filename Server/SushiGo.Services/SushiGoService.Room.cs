using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.ServiceModel;
using System.Threading;
using SushiGo.Logic;
using SushiGo.Logic.Accounts;
using SushiGo.Logic.Lobbies;
using SushiGo.Logic.Matches;
using SushiGo.Services.Contracts;
using SushiGo.Services.Matches;
using SushiGo.Services.Rooms;

namespace SushiGo.Services
{
    public partial class SushiGoService : IRoomService
    {
        private Player roomPlayer;

        // TODO: Add the try/catch fault boundary and TryCreateRoom with Serilog logging (standard 15.5).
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

        // TODO: Add the try/catch fault boundary and TryJoinRoom with Serilog logging (standard 15.5).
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

        public void SelectCard(string cardRoot)
        {
            try
            {
                TryRunOnCurrentMatch((flow, profileId) => flow.SelectCard(profileId, cardRoot));
            }
            catch (Exception ex)
            {
                logger.Error($"Could not select card {cardRoot}", ex);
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

        private void TryRunOnCurrentMatch(Action<MatchFlow, int> action)
        {
            Player player = roomPlayer;

            if (player != null && MatchFlowRegistry.TryFindByPlayer(player.ProfileId, out MatchFlow flow))
            {
                action(flow, player.ProfileId);
            }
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

            NotifyRoomOfDeparture(remainingPlayers, leavingPlayer.Username, isLobbyClosed);

            logger.Info($"Profile {leavingPlayer.ProfileId} left their room");
        }

        private static void NotifyRoomOfDeparture(
            List<Player> remainingPlayers,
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

        private static Player GetSessionPlayer(Guid sessionToken)
        {
            if (!SessionRegistry.TryGetPlayer(sessionToken, out Player player))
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
    }
}