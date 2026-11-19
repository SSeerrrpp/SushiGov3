using System;
using System.Data.Entity.Core;
using System.ServiceModel;
using SushiGo.DataAccess;
using SushiGo.Logic;
using SushiGo.Services.Contracts;

namespace SushiGo.Services
{
    public partial class SushiGoService : IProfileService
    {
        private readonly ProfileStatsDao profileStatsDao = new ProfileStatsDao();
        private readonly ProfilePictureDao profilePictureDao = new ProfilePictureDao();
        private readonly ProfileDao profileDao = new ProfileDao();

        public ProfileStats GetStatistics(Guid sessionToken)
        {
            LoggedInPlayer player = GetSessionPlayer(sessionToken);

            return FindStatistics(player.ProfileId);
        }

        public UpdateFavoriteColorStatus UpdateFavoriteColor(Guid sessionToken, string favoriteColor)
        {
            try
            {
                return TryUpdateFavoriteColor(sessionToken, favoriteColor);
            }
            catch (FaultException<ServiceFault>)
            {
                throw;
            }
            catch (EntityException)
            {
                // TODO: Log this error with log4net (Phase A4).
                throw FaultFactory.Create(ServiceErrorCode.DatabaseUnavailable);
            }
            catch (Exception)
            {
                // TODO: Log this error with log4net (Phase A4).
                throw FaultFactory.Create(ServiceErrorCode.Unexpected);
            }
        }

        private ProfileStats FindStatistics(int profileId)
        {
            ProfileStatsSummary summary = profileStatsDao.FindProfileStats(profileId);
            
            if(summary == null)
            {
                summary = new ProfileStatsSummary();
            }

            return new ProfileStats
            {
                GamesPlayed = summary.GamesPlayed,
                GamesWon = summary.GamesWon,
                TotalPoints = summary.TotalPoints,
                HighestScore = summary.HighestScore
            };
        }

        private UpdateFavoriteColorStatus TryUpdateFavoriteColor(Guid sessionToken, string favoriteColor)
        {
            LoggedInPlayer player = GetSessionPlayer(sessionToken);
            string trimmedColor = favoriteColor?.Trim();

            if (!ProfileValidator.IsValidFavoriteColor(trimmedColor))
            {
                return UpdateFavoriteColorStatus.InvalidColor;
            }

            string normalizedColor = trimmedColor.ToUpperInvariant();
            profileDao.UpdateFavoriteColor(player.ProfileId, normalizedColor);
            player.FavoriteColor = normalizedColor;

            return UpdateFavoriteColorStatus.Success;
        }
    }
}
