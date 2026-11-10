using System;
using SushiGo.DataAccess;
using SushiGo.Logic;
using SushiGo.Services.Contracts;

namespace SushiGo.Services
{
    public partial class SushiGoService : IProfileService
    {
        private readonly ProfileStatsDao profileStatsDao = new ProfileStatsDao();

        public ProfileStats GetStatistics(Guid sessionToken)
        {
            LoggedInPlayer player = GetSessionPlayer(sessionToken);
            ProfileStatsSummary summary = profileStatsDao.FindProfileStats(player.ProfileId);

            if (summary == null)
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
