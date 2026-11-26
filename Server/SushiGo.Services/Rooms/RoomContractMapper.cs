using System;
using SushiGo.Logic.Accounts;
using SushiGo.Logic.Lobbies;
using SushiGo.Services.Contracts;

namespace SushiGo.Services.Rooms
{
    public static class RoomContractMapper
    {
        public static RoomPlayer ToRoomPlayer(Player player)
        {
            return new RoomPlayer
            {
                Username = player.Username,
                FavoriteColor = player.FavoriteColor,
                AvatarId = player.AvatarId
            };
        }

        public static JoinRoomStatus ToJoinRoomStatus(JoinLobbyStatus joinStatus)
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
                case JoinLobbyStatus.MatchInProgress:
                    return JoinRoomStatus.MatchInProgress;
                default:
                    throw new ArgumentOutOfRangeException(nameof(joinStatus));
            }
        }

        public static StartMatchStatus ToStartMatchStatus(StartLobbyMatchStatus startStatus)
        {
            switch (startStatus)
            {
                case StartLobbyMatchStatus.Success:
                    return StartMatchStatus.Success;
                case StartLobbyMatchStatus.NotHost:
                    return StartMatchStatus.NotHost;
                case StartLobbyMatchStatus.NotEnoughPlayers:
                    return StartMatchStatus.NotEnoughPlayers;
                case StartLobbyMatchStatus.InvalidSettings:
                    return StartMatchStatus.InvalidSettings;
                case StartLobbyMatchStatus.MatchInProgress:
                    return StartMatchStatus.MatchInProgress;
                default:
                    throw new ArgumentOutOfRangeException(nameof(startStatus));
            }
        }
    }
}
