using System;
using System.Collections.Generic;
using System.Linq;
using SushiGo.Domain;
using SushiGo.Logic.Cards;

namespace SushiGo.Logic.Matches
{
    public static class MatchScoring
    {
        public static int ScoreRoundCards(IReadOnlyList<CardDefinition> playedCards)
        {
            return ScoreNigiriAndWasabi(playedCards)
                + ScoreTempura(playedCards)
                + ScoreSashimi(playedCards)
                + ScoreDumplings(playedCards);
        }

        public static int ScoreNigiriAndWasabi(IReadOnlyList<CardDefinition> playedCards)
        {
            int points = 0;
            int unusedWasabi = 0;

            foreach (CardDefinition card in playedCards)
            {
                if (card.Type == CardType.Wasabi)
                {
                    unusedWasabi++;
                }
                else if (card.Type == CardType.Nigiri && unusedWasabi > 0)
                {
                    points += card.Value * ScoringRules.WasabiMultiplier;
                    unusedWasabi--;
                }
                else if (card.Type == CardType.Nigiri)
                {
                    points += card.Value;
                }
            }

            return points;
        }

        public static int ScoreTempura(IReadOnlyList<CardDefinition> playedCards)
        {
            return ScoreSets(
                playedCards,
                CardType.Tempura,
                ScoringRules.TempuraSetSize,
                ScoringRules.TempuraSetPoints);
        }

        public static int ScoreSashimi(IReadOnlyList<CardDefinition> playedCards)
        {
            return ScoreSets(
                playedCards,
                CardType.Sashimi,
                ScoringRules.SashimiSetSize,
                ScoringRules.SashimiSetPoints);
        }

        public static int ScoreDumplings(IReadOnlyList<CardDefinition> playedCards)
        {
            int dumplings = CountCards(playedCards, CardType.Dumpling);
            int scoredDumplings = Math.Min(dumplings, ScoringRules.DumplingPointsByCount.Count - 1);

            return ScoringRules.DumplingPointsByCount[scoredDumplings];
        }

        public static int CountMakiRolls(IReadOnlyList<CardDefinition> playedCards)
        {
            return playedCards
                .Where(card => card.Type == CardType.MakiRoll)
                .Sum(card => card.Value);
        }

        public static int CountPuddings(IReadOnlyList<CardDefinition> playedCards)
        {
            return CountCards(playedCards, CardType.Pudding);
        }

        public static List<int> ScoreMaki(IReadOnlyList<int> rollsPerPlayer)
        {
            List<int> points = CreateZeroScores(rollsPerPlayer.Count);
            int mostRolls = rollsPerPlayer.Max();

            if (mostRolls == 0)
            {
                return points;
            }

            List<int> firstPlace = FindPlayersWith(rollsPerPlayer, mostRolls);
            SplitPoints(points, firstPlace, ScoringRules.MakiMostRollsPoints);
            int secondMostRolls = rollsPerPlayer.Where(rolls => rolls < mostRolls).DefaultIfEmpty(0).Max();

            if (firstPlace.Count == 1 && secondMostRolls > 0)
            {
                List<int> secondPlace = FindPlayersWith(rollsPerPlayer, secondMostRolls);
                SplitPoints(points, secondPlace, ScoringRules.MakiSecondMostRollsPoints);
            }

            return points;
        }

        public static List<int> ScorePudding(IReadOnlyList<int> puddingsPerPlayer)
        {
            List<int> points = CreateZeroScores(puddingsPerPlayer.Count);
            int mostPuddings = puddingsPerPlayer.Max();
            int fewestPuddings = puddingsPerPlayer.Min();

            if (mostPuddings == fewestPuddings)
            {
                return points;
            }

            SplitPoints(points, FindPlayersWith(puddingsPerPlayer, mostPuddings), ScoringRules.PuddingMostPoints);

            if (puddingsPerPlayer.Count >= ScoringRules.MinPlayersForPuddingPenalty)
            {
                List<int> fewestPlace = FindPlayersWith(puddingsPerPlayer, fewestPuddings);
                SplitPoints(points, fewestPlace, -ScoringRules.PuddingFewestPenalty);
            }

            return points;
        }

        public static List<bool> FindWinners(IReadOnlyList<int> totalPoints, IReadOnlyList<int> puddingsPerPlayer)
        {
            int bestTotal = totalPoints.Max();
            List<int> leaders = FindPlayersWith(totalPoints, bestTotal);
            int mostLeaderPuddings = leaders.Max(player => puddingsPerPlayer[player]);

            return Enumerable.Range(0, totalPoints.Count)
                .Select(player => totalPoints[player] == bestTotal
                    && puddingsPerPlayer[player] == mostLeaderPuddings)
                .ToList();
        }

        public static List<int> FindPlacements(IReadOnlyList<int> totalPoints, IReadOnlyList<int> puddingsPerPlayer)
        {
            return Enumerable.Range(0, totalPoints.Count)
                .Select(player => CountPlayersAhead(totalPoints, puddingsPerPlayer, player) + 1)
                .ToList();
        }

        private static int ScoreSets(
            IReadOnlyList<CardDefinition> playedCards,
            CardType setType,
            int setSize,
            int setPoints)
        {
            return CountCards(playedCards, setType) / setSize * setPoints;
        }

        private static int CountPlayersAhead(
            IReadOnlyList<int> totalPoints,
            IReadOnlyList<int> puddingsPerPlayer,
            int player)
        {
            return Enumerable.Range(0, totalPoints.Count)
                .Count(otherPlayer => totalPoints[otherPlayer] > totalPoints[player]
                    || (totalPoints[otherPlayer] == totalPoints[player]
                        && puddingsPerPlayer[otherPlayer] > puddingsPerPlayer[player]));
        }

        private static int CountCards(IReadOnlyList<CardDefinition> playedCards, CardType type)
        {
            return playedCards.Count(card => card.Type == type);
        }

        private static List<int> FindPlayersWith(IReadOnlyList<int> values, int value)
        {
            return Enumerable.Range(0, values.Count)
                .Where(player => values[player] == value)
                .ToList();
        }

        private static List<int> CreateZeroScores(int playerCount)
        {
            return Enumerable.Repeat(0, playerCount).ToList();
        }

        private static void SplitPoints(List<int> points, List<int> players, int totalPoints)
        {
            int share = totalPoints / players.Count;

            foreach (int player in players)
            {
                points[player] += share;
            }
        }
    }
}
