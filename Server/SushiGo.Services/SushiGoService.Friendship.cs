using System;
using System.Collections.Generic;
using System.Data.Entity.Core;
using System.Linq;
using System.ServiceModel;
using SushiGo.DataAccess;
using SushiGo.Logic;
using SushiGo.Services.Contracts;

namespace SushiGo.Services
{
    public partial class SushiGoService : IFriendshipService
    {
        private readonly FriendshipDao friendshipDao = new FriendshipDao();

        public List<Friend> GetFriends(Guid sessionToken)
        {
            LoggedInPlayer player = GetSessionPlayer(sessionToken);
            List<FriendSummary> summaries = friendshipDao.FindFriends(player.ProfileId);

                return summaries
                .Select(summary => new Friend
                {
                    Username = summary.Username,
                    FavoriteColor = summary.FavoriteColor,
                    AvatarId = summary.AvatarId
                }).ToList();
        }

        public SearchPlayersResult SearchPlayers(Guid sessionToken, string username)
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

        private SearchPlayersResult TrySearchPlayers(Guid sessionToken, string username)
        {
            LoggedInPlayer player = GetSessionPlayer(sessionToken);
            string trimmedUsername = username?.Trim();

            if (!ProfileValidator.IsValidSearchQuery(trimmedUsername))
            {
                return new SearchPlayersResult
                {
                    Status = SearchPlayersStatus.InvalidQuery,
                    Players = new List<FoundPlayer>()
                };
            }

            List<FoundPlayerSummary> summaries = friendshipDao.FindPlayers(
                player.ProfileId,
                trimmedUsername,
                ProfileRules.MaxSearchResults);

            return new SearchPlayersResult
            {
                Status = SearchPlayersStatus.Success,
                Players = ToFoundPlayers(summaries)
            };
        }

        private static List<FoundPlayer> ToFoundPlayers(List<FoundPlayerSummary> summaries)
        {
            return summaries
                .Select(summary => new FoundPlayer
                {
                    Username = summary.Username,
                    FavoriteColor = summary.FavoriteColor,
                    IsFriend = summary.IsFriend
                })
                .ToList();
        }
    }
}
