using System;
using System.Collections.Generic;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.ServiceModel;
using SushiGo.DataAccess;
using SushiGo.DataAccess.Entities;
using SushiGo.DataAccess.Models;
using SushiGo.Domain;
using SushiGo.Logic.Accounts;
using SushiGo.Services.Contracts;

namespace SushiGo.Services
{
    public partial class SushiGoService : IFriendshipService
    {
        private readonly FriendshipDao friendshipDao = new FriendshipDao();

        public List<ListedPlayer> GetFriends(Guid sessionToken)
        {
            Player player = GetSessionPlayer(sessionToken);
            List<PlayerSummary> summaries = friendshipDao.FindFriends(player.ProfileId);

            return ToListedPlayers(summaries);
        }

        public List<ListedPlayer> GetFriendRequests(Guid sessionToken)
        {
            try
            {
                return TryGetFriendRequests(sessionToken);
            }
            catch (FaultException<ServiceFault>)
            {
                throw;
            }
            catch (EntityException ex)
            {
                logger.Error("Database unavailable while loading friend requests", ex);
                throw FaultFactory.Create(ServiceErrorCode.DatabaseUnavailable);
            }
            catch (Exception ex)
            {
                logger.Error("Unexpected error while loading friend requests", ex);
                throw FaultFactory.Create(ServiceErrorCode.Unexpected);
            }
        }

        private List<ListedPlayer> TryGetFriendRequests(Guid sessionToken)
        {
            Player player = GetSessionPlayer(sessionToken);
            List<PlayerSummary> summaries = friendshipDao.FindFriendRequests(player.ProfileId);

            return ToListedPlayers(summaries);
        }

        public List<ListedPlayer> SearchPlayers(Guid sessionToken, string username)
        {
            try
            {
                return TrySearchPlayers(sessionToken, username);
            }
            catch (FaultException<ServiceFault>)
            {
                throw;
            }
            catch (EntityException ex)
            {
                logger.Error("Database unavailable while searching players", ex);
                throw FaultFactory.Create(ServiceErrorCode.DatabaseUnavailable);
            }
            catch (Exception ex)
            {
                logger.Error("Unexpected error while searching players", ex);
                throw FaultFactory.Create(ServiceErrorCode.Unexpected);
            }
        }

        private List<ListedPlayer> TrySearchPlayers(Guid sessionToken, string username)
        {
            Player player = GetSessionPlayer(sessionToken);
            string trimmedUsername = username?.Trim();

            if (!AccountValidator.IsValidUsername(trimmedUsername))
            {
                return new List<ListedPlayer>();
            }

            List<PlayerSummary> summaries = friendshipDao.FindPlayers(
                player.ProfileId,
                trimmedUsername,
                AccountRules.MaxSearchResults);

            return ToListedPlayers(summaries);
        }

        public SendFriendRequestStatus SendFriendRequest(Guid sessionToken, string username)
        {
            try
            {
                return TrySendFriendRequest(sessionToken, username);
            }
            catch (FaultException<ServiceFault>)
            {
                throw;
            }
            catch (EntityException ex)
            {
                logger.Error("Database unavailable while sending a friend request", ex);
                throw FaultFactory.Create(ServiceErrorCode.DatabaseUnavailable);
            }
            catch (Exception ex)
            {
                logger.Error("Unexpected error while sending a friend request", ex);
                throw FaultFactory.Create(ServiceErrorCode.Unexpected);
            }
        }

        private SendFriendRequestStatus TrySendFriendRequest(Guid sessionToken, string username)
        {
            Player player = GetSessionPlayer(sessionToken);
            PlayerSummary otherPlayer = FindOtherPlayer(player, username);

            if (otherPlayer == null)
            {
                return SendFriendRequestStatus.PlayerNotFound;
            }

            Friendship friendship = friendshipDao.FindFriendship(player.ProfileId, otherPlayer.ProfileId);

            return friendship == null
                ? CreateFriendRequest(player.ProfileId, otherPlayer.ProfileId)
                : AnswerExistingFriendship(friendship, player.ProfileId);
        }

        public RemoveFriendStatus RemoveFriend(Guid sessionToken, string username)
        {
            try
            {
                return TryRemoveFriend(sessionToken, username);
            }
            catch (FaultException<ServiceFault>)
            {
                throw;
            }
            catch (EntityException ex)
            {
                logger.Error("Database unavailable while removing a friend", ex);
                throw FaultFactory.Create(ServiceErrorCode.DatabaseUnavailable);
            }
            catch (Exception ex)
            {
                logger.Error("Unexpected error while removing a friend", ex);
                throw FaultFactory.Create(ServiceErrorCode.Unexpected);
            }
        }

        private RemoveFriendStatus TryRemoveFriend(Guid sessionToken, string username)
        {
            Player player = GetSessionPlayer(sessionToken);
            Friendship friendship = FindFriendshipWith(player, username);

            if (friendship == null || friendship.Status != FriendshipStatus.Accepted)
            {
                return RemoveFriendStatus.NotFriends;
            }

            friendshipDao.DeleteFriendship(friendship.FriendshipId);
            return RemoveFriendStatus.Removed;
        }

        public DeclineFriendRequestStatus DeclineFriendRequest(Guid sessionToken, string username)
        {
            try
            {
                return TryDeclineFriendRequest(sessionToken, username);
            }
            catch (FaultException<ServiceFault>)
            {
                throw;
            }
            catch (EntityException ex)
            {
                logger.Error("Database unavailable while declining a friend request", ex);
                throw FaultFactory.Create(ServiceErrorCode.DatabaseUnavailable);
            }
            catch (Exception ex)
            {
                logger.Error("Unexpected error while declining a friend request", ex);
                throw FaultFactory.Create(ServiceErrorCode.Unexpected);
            }
        }

        private DeclineFriendRequestStatus TryDeclineFriendRequest(Guid sessionToken, string username)
        {
            Player player = GetSessionPlayer(sessionToken);
            Friendship friendship = FindFriendshipWith(player, username);

            if (friendship == null
                || friendship.Status != FriendshipStatus.Pending
                || friendship.ReceiverId != player.ProfileId)
            {
                return DeclineFriendRequestStatus.NoRequest;
            }

            friendshipDao.DeleteFriendship(friendship.FriendshipId);
            return DeclineFriendRequestStatus.Declined;
        }

        private SendFriendRequestStatus CreateFriendRequest(int requesterId, int receiverId)
        {
            try
            {
                friendshipDao.CreateRequest(requesterId, receiverId);
                return SendFriendRequestStatus.Sent;
            }
            catch (DbUpdateException)
            {
                Friendship friendship = friendshipDao.FindFriendship(requesterId, receiverId);

                if (friendship == null)
                {
                    throw;
                }

                return AnswerExistingFriendship(friendship, requesterId);
            }
        }

        private SendFriendRequestStatus AnswerExistingFriendship(Friendship friendship, int profileId)
        {
            if (friendship.Status == FriendshipStatus.Accepted)
            {
                return SendFriendRequestStatus.AlreadyFriends;
            }

            if (friendship.RequesterId == profileId)
            {
                return SendFriendRequestStatus.AlreadySent;
            }

            friendshipDao.AcceptRequest(friendship.FriendshipId);
            return SendFriendRequestStatus.Accepted;
        }

        private Friendship FindFriendshipWith(Player player, string username)
        {
            PlayerSummary otherPlayer = FindOtherPlayer(player, username);

            return otherPlayer == null
                ? null
                : friendshipDao.FindFriendship(player.ProfileId, otherPlayer.ProfileId);
        }

        private PlayerSummary FindOtherPlayer(Player player, string username)
        {
            PlayerSummary otherPlayer = FindPlayerSummary(username);

            return otherPlayer != null && otherPlayer.ProfileId != player.ProfileId ? otherPlayer : null;
        }

        private PlayerFriendshipStatus FindFriendshipStatus(int profileId, int otherProfileId)
        {
            Friendship friendship = friendshipDao.FindFriendship(profileId, otherProfileId);

            if (friendship == null)
            {
                return PlayerFriendshipStatus.None;
            }

            if (friendship.Status == FriendshipStatus.Accepted)
            {
                return PlayerFriendshipStatus.Friends;
            }

            return friendship.RequesterId == profileId
                ? PlayerFriendshipStatus.RequestSent
                : PlayerFriendshipStatus.RequestReceived;
        }

        private static List<ListedPlayer> ToListedPlayers(List<PlayerSummary> summaries)
        {
            return summaries
                .Select(summary => new ListedPlayer
                {
                    Username = summary.Username,
                    FavoriteColor = summary.FavoriteColor,
                    AvatarId = summary.AvatarId
                })
                .ToList();
        }
    }
}
