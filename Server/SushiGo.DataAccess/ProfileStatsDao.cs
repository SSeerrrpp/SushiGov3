using System;
using System.Collections.Generic;
using SushiGo.DataAccess.Entities;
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

        public void RecordMatchScores(IEnumerable<PlayerFinalScore> scores)
        {
            using (SushiGoContext context = new SushiGoContext())
            {
                foreach (PlayerFinalScore score in scores)
                {
                    ProfileStats stats = context.ProfileStats.Find(score.ProfileId);
                    stats.GamesPlayed++;
                    stats.GamesWon += score.IsWinner ? 1 : 0;
                    stats.TotalPoints += score.Points;
                    stats.HighestScore = Math.Max(stats.HighestScore, score.Points);
                }

                context.SaveChanges();
            }
        }
    }
}
