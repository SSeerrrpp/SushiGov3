using System;
using System.Collections.Generic;
using System.Linq;
using SushiGo.DataAccess;
using SushiGo.DataAccess.Entities;
using SushiGo.DataAccess.Models;
using SushiGo.Domain;
using SushiGo.Logic.Accounts;
using SushiGo.Logic.Lobbies;
using SushiGo.Services.Contracts;

namespace SushiGo.Services.Rooms
{
    public class RoomInviter
    {
        private static readonly RoomInvitationRegistry invitations = new RoomInvitationRegistry();

        private readonly ProfileDao profileDao = new ProfileDao();
        private readonly FriendshipDao friendshipDao = new FriendshipDao();

        public InviteToRoomStatus Invite(Player sender, string username)
        {
            string trimmedUsername = username?.Trim();
            PlayerSummary receiver = AccountValidator.IsValidUsername(trimmedUsername)
                ? profileDao.FindPlayerProfile(trimmedUsername)
                : null;

            if (receiver == null || receiver.ProfileId == sender.ProfileId)
            {
                return InviteToRoomStatus.PlayerNotFound;
            }

            Friendship friendship = friendshipDao.FindFriendship(sender.ProfileId, receiver.ProfileId);

            if (friendship == null || friendship.Status != FriendshipStatus.Accepted)
            {
                return InviteToRoomStatus.NotFriends;
            }

            return InviteToSenderRoom(sender, receiver.ProfileId);
        }

        public static List<RoomInvitation> FindInvitations(int profileId, DateTime now)
        {
            return invitations.FindFor(profileId, now)
                .Where(invitation => LobbyRegistry.IsJoinable(invitation.RoomCode))
                .Select(invitation => new RoomInvitation
                {
                    Username = invitation.Sender.Username,
                    FavoriteColor = invitation.Sender.FavoriteColor,
                    AvatarId = invitation.Sender.AvatarId,
                    RoomCode = invitation.RoomCode,
                    SecondsLeft = invitation.GetSecondsLeft(now)
                })
                .ToList();
        }

        private static InviteToRoomStatus InviteToSenderRoom(Player sender, int receiverProfileId)
        {
            string roomCode = LobbyRegistry.FindLobbyCode(sender.ProfileId);

            if (roomCode == null)
            {
                return InviteToRoomStatus.NotInRoom;
            }

            if (LobbyRegistry.FindLobbyCode(receiverProfileId) == roomCode)
            {
                return InviteToRoomStatus.AlreadyInRoom;
            }

            if (!LobbyRegistry.IsJoinable(roomCode))
            {
                return InviteToRoomStatus.RoomUnavailable;
            }

            return invitations.TryAdd(sender, receiverProfileId, roomCode, DateTime.UtcNow)
                ? InviteToRoomStatus.Sent
                : InviteToRoomStatus.AlreadyInvited;
        }
    }
}
