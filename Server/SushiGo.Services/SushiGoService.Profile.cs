using System;
using SushiGo.DataAccess;
using SushiGo.Logic;
using SushiGo.Services.Contracts;

namespace SushiGo.Services
{
    public partial class SushiGoService : IProfileService
    {
        private readonly ProfileStatsDao profileStatsDao = new ProfileStatsDao();
        private readonly ProfilePictureDao profilePictureDao = new ProfilePictureDao();

        public ProfileStats GetStatistics(Guid sessionToken)
        {
            LoggedInPlayer player = GetSessionPlayer(sessionToken);

            return FindStatistics(player.ProfileId);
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
    }
}
