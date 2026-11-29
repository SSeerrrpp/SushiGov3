using System;
using System.Data.Entity;
using System.Linq.Expressions;
using SushiGo.Domain;
using System.Collections.Generic;
using SushiGo.DataAccess.Entities;
using System.Linq;
using SushiGo.DataAccess.Models;
using System.Data;

namespace SushiGo.DataAccess
{
    public class ProfileStatsDao
    {
        private static readonly Dictionary<LeaderboardCategory, Expression<Func<ProfileStats, int>>> valueSelectors =
            new Dictionary<LeaderboardCategory, Expression<Func<ProfileStats, int>>>
            {
                        { LeaderboardCategory.GamesWon, stats => stats.GamesWon },
                        { LeaderboardCategory.HighestScore, stats => stats.HighestScore },
                        { LeaderboardCategory.TotalPoints, stats => stats.TotalPoints },
                        { LeaderboardCategory.GamesPlayed, stats => stats.GamesPlayed }
            };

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

        public List<LeaderboardRow> FindLeaderboard(int profileId, LeaderboardCategory category, int size)
        {
            Expression<Func<ProfileStats, int>> valueSelector = valueSelectors[category];
            Func<ProfileStats, int> getValue = valueSelector.Compile();

            using (SushiGoContext context = new SushiGoContext())
            {
                IQueryable<ProfileStats> rankedStats = context.ProfileStats
                    .Include(stats => stats.Profile)
                    .Where(stats => stats.Profile.Account.IsVerified && !stats.Profile.Account.IsDeactivated);

                List<LeaderboardRow> leaderboard = rankedStats
                    .OrderByDescending(valueSelector)
                    .ThenBy(stats => stats.Profile.Username)
                    .Take(size)
                    .ToList()
                    .Select(stats => ToLeaderboardRow(stats, getValue(stats)))
                    .ToList();

                foreach (LeaderboardRow row in leaderboard)
                {
                    row.Position = leaderboard.Count(other => other.Value > row.Value) + 1;
                }

                ProfileStats playerStats = rankedStats.First(stats => stats.ProfileId == profileId);
                int playerValue = getValue(playerStats);
                LeaderboardRow playerRow = ToLeaderboardRow(playerStats, playerValue);
                playerRow.Position = rankedStats.Select(valueSelector).Count(value => value > playerValue) + 1;
                leaderboard.Add(playerRow);

                return leaderboard;
            }

        }

        private static LeaderboardRow ToLeaderboardRow(ProfileStats stats, int value)
        {
            return new LeaderboardRow
            {
                Username = stats.Profile.Username,
                AvatarId = stats.Profile.AvatarId,
                Value = value
            };
        }
    }
}
