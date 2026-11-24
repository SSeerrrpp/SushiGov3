using System;
using System.Data.Entity.Core;
using System.ServiceModel;
using log4net;
using SushiGo.DataAccess;
using SushiGo.Logic;
using SushiGo.Services.Contracts;

namespace SushiGo.Services
{
    public partial class SushiGoService : IProfileService
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(SushiGoService));
        private readonly ProfileStatsDao profileStatsDao = new ProfileStatsDao();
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
            catch (EntityException ex)
            {
                logger.Error("Database unavailable while updating a favorite color", ex);
                throw FaultFactory.Create(ServiceErrorCode.DatabaseUnavailable);
            }
            catch (Exception ex)
            {
                logger.Error("Unexpected error while updating a favorite color", ex);
                throw FaultFactory.Create(ServiceErrorCode.Unexpected);
            }
        }

        public UpdateAvatarStatus UpdateAvatar(Guid sessionToken, byte avatarId)
        {
            try
            {
                return TryUpdateAvatar(sessionToken, avatarId);
            }
            catch (FaultException<ServiceFault>)
            {
                throw;
            }
            catch (EntityException ex)
            {
                logger.Error($"Database unavailable while updating avatar {avatarId}", ex);
                throw FaultFactory.Create(ServiceErrorCode.DatabaseUnavailable);
            }
            catch (Exception ex)
            {
                logger.Error($"Unexpected error while updating avatar {avatarId}", ex);
                throw FaultFactory.Create(ServiceErrorCode.Unexpected);
            }
        }

        public PlayerProfileResult GetPlayerProfile(Guid sessionToken, string username)
        {
            try
            {
                return TryGetPlayerProfile(sessionToken, username);
            }
            catch (FaultException<ServiceFault>)
            {
                throw;
            }
            catch (EntityException ex)
            {
                logger.Error("Database unavailable while loading a player profile", ex);
                throw FaultFactory.Create(ServiceErrorCode.DatabaseUnavailable);
            }
            catch (Exception ex)
            {
                logger.Error("Unexpected error while loading a player profile", ex);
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

        private UpdateAvatarStatus TryUpdateAvatar(Guid sessionToken, byte avatarId)
        {
            LoggedInPlayer player = GetSessionPlayer(sessionToken);

            if (!ProfileValidator.IsValidAvatarId(avatarId))
            {
                return UpdateAvatarStatus.InvalidAvatar;
            }

            profileDao.UpdateAvatar(player.ProfileId, avatarId);
            player.AvatarId = avatarId;

            return UpdateAvatarStatus.Success;
        }

        private PlayerProfileResult TryGetPlayerProfile(Guid sessionToken, string username)
        {
            GetSessionPlayer(sessionToken);
            string trimmedUsername = username?.Trim();
            PlayerProfileSummary summary = string.IsNullOrEmpty(trimmedUsername)
                ? null
                : profileDao.FindPlayerProfile(trimmedUsername);

            if (summary == null)
            {
                return new PlayerProfileResult { Status = PlayerProfileStatus.PlayerNotFound };
            }

            return new PlayerProfileResult
            {
                Status = PlayerProfileStatus.Success,
                Profile = new PlayerProfile
                {
                    Username = summary.Username,
                    FavoriteColor = summary.FavoriteColor,
                    AvatarId = summary.AvatarId,
                    Statistics = FindStatistics(summary.ProfileId)
                }
            };
        }
    }
}
