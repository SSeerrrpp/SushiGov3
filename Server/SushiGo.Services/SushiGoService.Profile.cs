using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.ServiceModel;
using log4net;
using SushiGo.DataAccess;
using SushiGo.DataAccess.Models;
using SushiGo.Domain;
using SushiGo.Logic;
using SushiGo.Logic.Accounts;
using SushiGo.Services.Contracts;
using SushiGo.Services.Rooms;

namespace SushiGo.Services
{
    public partial class SushiGoService : IProfileService
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(SushiGoService));
        private readonly ProfileStatsDao profileStatsDao = new ProfileStatsDao();
        private readonly ProfileDao profileDao = new ProfileDao();

        public ProfileStats GetStatistics(Guid sessionToken)
        {
            Player player = GetSessionPlayer(sessionToken);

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
            catch (DataException ex)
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
            catch (DataException ex)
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

        public PlayerProfile GetPlayerProfile(Guid sessionToken, string username)
        {
            try
            {
                return TryGetPlayerProfile(sessionToken, username);
            }
            catch (FaultException<ServiceFault>)
            {
                throw;
            }
            catch (DataException ex)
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

        public PlayerNotifications GetNotifications(Guid sessionToken)
        {
            try
            {
                return TryGetNotifications(sessionToken);
            }
            catch (FaultException<ServiceFault>)
            {
                throw;
            }
            catch (DataException ex)
            {
                logger.Error("Database unavailable while loading notifications", ex);
                throw FaultFactory.Create(ServiceErrorCode.DatabaseUnavailable);
            }
            catch (Exception ex)
            {
                logger.Error("Unexpected error while loading notifications", ex);
                throw FaultFactory.Create(ServiceErrorCode.Unexpected);
            }
        }

        public List<LeaderboardEntry> GetLeaderboard(Guid sessionToken, LeaderboardCategory category)
        {
            Player player = GetSessionPlayer(sessionToken);

            try
            {
                return profileStatsDao
                    .FindLeaderboard(player.ProfileId, category, GameRules.LeaderboardSize)
                    .Select(ToLeaderboardEntry)
                    .ToList();
            }
            catch (DataException ex)
            {
                logger.Error($"Database unavailable while loading the {category} leadboard", ex);
                throw FaultFactory.Create(ServiceErrorCode.DatabaseUnavailable);
            }
            catch (Exception ex)
            {
                logger.Error($"Unexpected error while loading the {category} leaderboard", ex);
                throw FaultFactory.Create(ServiceErrorCode.Unexpected);
            }
        }

        private PlayerNotifications TryGetNotifications(Guid sessionToken)
        {
            Player player = GetSessionPlayer(sessionToken);

            return new PlayerNotifications
            {
                FriendRequests = ToListedPlayers(friendshipDao.FindFriendRequests(player.ProfileId)),
                RoomInvitations = RoomInviter.FindInvitations(player.ProfileId, DateTime.UtcNow)
            };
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

        private static LeaderboardEntry ToLeaderboardEntry(LeaderboardRow row)
        {
            return new LeaderboardEntry
            {
                Position = row.Position,
                Username = row.Username,
                AvatarId = row.AvatarId,
                Value = row.Value
            };
        }

        private UpdateFavoriteColorStatus TryUpdateFavoriteColor(Guid sessionToken, string favoriteColor)
        {
            Player player = GetSessionPlayer(sessionToken);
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
            Player player = GetSessionPlayer(sessionToken);

            if (!ProfileValidator.IsValidAvatarId(avatarId))
            {
                return UpdateAvatarStatus.InvalidAvatar;
            }

            profileDao.UpdateAvatar(player.ProfileId, avatarId);
            player.AvatarId = avatarId;

            return UpdateAvatarStatus.Success;
        }

        private PlayerProfile TryGetPlayerProfile(Guid sessionToken, string username)
        {
            Player player = GetSessionPlayer(sessionToken);
            PlayerSummary summary = FindPlayerSummary(username);

            if (summary == null)
            {
                return null;
            }

            return new PlayerProfile
            {
                Username = summary.Username,
                FavoriteColor = summary.FavoriteColor,
                AvatarId = summary.AvatarId,
                Statistics = FindStatistics(summary.ProfileId),
                FriendshipStatus = FindFriendshipStatus(player.ProfileId, summary.ProfileId)
            };
        }

        private PlayerSummary FindPlayerSummary(string username)
        {
            string trimmedUsername = username?.Trim();

            return AccountValidator.IsValidUsername(trimmedUsername)
                ? profileDao.FindPlayerProfile(trimmedUsername)
                : null;
        }
    }
}
