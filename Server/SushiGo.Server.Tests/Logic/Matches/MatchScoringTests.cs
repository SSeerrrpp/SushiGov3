using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SushiGo.Logic.Cards;
using SushiGo.Logic.Matches;

namespace SushiGo.Server.Tests.Logic.Matches
{
    [TestClass]
    public class MatchScoringTests
    {
        private const char ListSeparator = ',';

        [TestMethod]
        [DataRow("EggNigiri", 1)]
        [DataRow("SalmonNigiri", 2)]
        [DataRow("SquidNigiri", 3)]
        [DataRow("Wasabi,SquidNigiri", 9)]
        [DataRow("Wasabi,SalmonNigiri,SalmonNigiri", 8)]
        [DataRow("SalmonNigiri,Wasabi", 2)]
        [DataRow("Wasabi,Wasabi,EggNigiri,SquidNigiri", 12)]
        [DataRow("Wasabi", 0)]
        public void ScoreNigiriAndWasabi_PlayedCards_ReturnsRulePoints(string cardRoots, int expectedPoints)
        {
            List<CardDefinition> playedCards = CreateCards(cardRoots);

            int points = MatchScoring.ScoreNigiriAndWasabi(playedCards);

            Assert.AreEqual(expectedPoints, points);
        }

        [TestMethod]
        [DataRow(0, 0)]
        [DataRow(1, 0)]
        [DataRow(2, 5)]
        [DataRow(3, 5)]
        [DataRow(4, 10)]
        public void ScoreTempura_TempuraCount_ReturnsFivePerPair(int tempuraCount, int expectedPoints)
        {
            List<CardDefinition> playedCards = CreateCopies("Tempura", tempuraCount);

            int points = MatchScoring.ScoreTempura(playedCards);

            Assert.AreEqual(expectedPoints, points);
        }

        [TestMethod]
        [DataRow(2, 0)]
        [DataRow(3, 10)]
        [DataRow(5, 10)]
        [DataRow(6, 20)]
        public void ScoreSashimi_SashimiCount_ReturnsTenPerSetOfThree(int sashimiCount, int expectedPoints)
        {
            List<CardDefinition> playedCards = CreateCopies("Sashimi", sashimiCount);

            int points = MatchScoring.ScoreSashimi(playedCards);

            Assert.AreEqual(expectedPoints, points);
        }

        [TestMethod]
        [DataRow(0, 0)]
        [DataRow(1, 1)]
        [DataRow(2, 3)]
        [DataRow(3, 6)]
        [DataRow(4, 10)]
        [DataRow(5, 15)]
        [DataRow(7, 15)]
        public void ScoreDumplings_DumplingCount_ReturnsRulePoints(int dumplingCount, int expectedPoints)
        {
            List<CardDefinition> playedCards = CreateCopies("Dumpling", dumplingCount);

            int points = MatchScoring.ScoreDumplings(playedCards);

            Assert.AreEqual(expectedPoints, points);
        }

        [TestMethod]
        public void ScoreRoundCards_MixedCards_AddsEveryRoundRule()
        {
            List<CardDefinition> playedCards = CreateCards(
                "Wasabi,SalmonNigiri,Tempura,Tempura,Sashimi,Dumpling,Dumpling,MakiRoll3,Pudding");

            int points = MatchScoring.ScoreRoundCards(playedCards);

            Assert.AreEqual(14, points);
        }

        [TestMethod]
        public void CountMakiRolls_MakiCards_AddsTheirRolls()
        {
            List<CardDefinition> playedCards = CreateCards("MakiRoll1,MakiRoll3,MakiRoll2,Tempura");

            int rolls = MatchScoring.CountMakiRolls(playedCards);

            Assert.AreEqual(6, rolls);
        }

        [TestMethod]
        [DataRow("3,1,0", "6,3,0")]
        [DataRow("3,3,1", "3,3,0")]
        [DataRow("2,1,1,0", "6,1,1,0")]
        [DataRow("4,4,4,1", "2,2,2,0")]
        [DataRow("5,0", "6,0")]
        [DataRow("0,0", "0,0")]
        public void ScoreMaki_RollsPerPlayer_ReturnsRulePoints(string rolls, string expectedPoints)
        {
            List<int> rollsPerPlayer = ParseNumbers(rolls);

            List<int> points = MatchScoring.ScoreMaki(rollsPerPlayer);

            CollectionAssert.AreEqual(ParseNumbers(expectedPoints), points);
        }

        [TestMethod]
        [DataRow("3,1", "6,0")]
        [DataRow("3,1,0", "6,0,-6")]
        [DataRow("2,2,0", "3,3,-6")]
        [DataRow("2,0,0", "6,-3,-3")]
        [DataRow("1,1,1", "0,0,0")]
        [DataRow("0,0,1,2", "-3,-3,0,6")]
        public void ScorePudding_PuddingsPerPlayer_ReturnsRulePoints(string puddings, string expectedPoints)
        {
            List<int> puddingsPerPlayer = ParseNumbers(puddings);

            List<int> points = MatchScoring.ScorePudding(puddingsPerPlayer);

            CollectionAssert.AreEqual(ParseNumbers(expectedPoints), points);
        }

        [TestMethod]
        [DataRow("40,35", "0,0", "true,false")]
        [DataRow("40,40", "2,1", "true,false")]
        [DataRow("40,40", "1,1", "true,true")]
        [DataRow("30,40,40", "5,0,0", "false,true,true")]
        public void FindWinners_TotalsAndPuddings_ReturnsRuleWinners(
            string totals,
            string puddings,
            string expectedWinners)
        {
            List<int> totalPoints = ParseNumbers(totals);
            List<int> puddingsPerPlayer = ParseNumbers(puddings);

            List<bool> winners = MatchScoring.FindWinners(totalPoints, puddingsPerPlayer);

            CollectionAssert.AreEqual(ParseBooleans(expectedWinners), winners);
        }

        [TestMethod]
        [DataRow("40,35", "0,0", "1,2")]
        [DataRow("40,40", "2,1", "1,2")]
        [DataRow("40,40", "1,1", "1,1")]
        [DataRow("30,40,40", "5,0,0", "3,1,1")]
        [DataRow("40,30,30,20", "0,2,1,0", "1,2,3,4")]
        [DataRow("40,30,30,20", "0,1,1,0", "1,2,2,4")]
        public void FindPlacements_TotalsAndPuddings_ReturnsRulePlacements(
            string totals,
            string puddings,
            string expectedPlacements)
        {
            List<int> totalPoints = ParseNumbers(totals);
            List<int> puddingsPerPlayer = ParseNumbers(puddings);

            List<int> placements = MatchScoring.FindPlacements(totalPoints, puddingsPerPlayer);

            CollectionAssert.AreEqual(ParseNumbers(expectedPlacements), placements);
        }

        private static List<CardDefinition> CreateCards(string cardRoots)
        {
            return cardRoots
                .Split(ListSeparator)
                .Select(CardCatalog.FindByRoot)
                .ToList();
        }

        private static List<CardDefinition> CreateCopies(string cardRoot, int copies)
        {
            return Enumerable.Repeat(CardCatalog.FindByRoot(cardRoot), copies).ToList();
        }

        private static List<int> ParseNumbers(string numbers)
        {
            return numbers
                .Split(ListSeparator)
                .Select(number => int.Parse(number, CultureInfo.InvariantCulture))
                .ToList();
        }

        private static List<bool> ParseBooleans(string booleans)
        {
            return booleans
                .Split(ListSeparator)
                .Select(bool.Parse)
                .ToList();
        }
    }
}
