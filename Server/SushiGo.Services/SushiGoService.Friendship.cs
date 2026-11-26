using System;
using System.Collections.Generic;
using System.Data.Entity.Core;
using System.Linq;
using System.ServiceModel;
using SushiGo.DataAccess;
using SushiGo.DataAccess.Models;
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
