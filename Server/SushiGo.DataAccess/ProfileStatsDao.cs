using System.Linq;
using SushiGo.DataAccess.Models;

namespace SushiGo.DataAccess
{
    public class ProfileStatsDao
    {
        public ProfileStatsSummary FindProfileStats(int profileId)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                return context.ProfileStats
                    .Where(profileStats => profileStats.ProfileId == profileId)
                    .Select(profileStats => new ProfileStatsSummary
                    {
                        GamesPlayed = profileStats.GamesPlayed,
                        GamesWon = profileStats.GamesWon,
                        TotalPoints = profileStats.TotalPoints,
                        HighestScore = profileStats.HighestScore
                    })
                    .FirstOrDefault();
            }
        }
    }
}
