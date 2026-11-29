using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SushiGo.Domain;
using SushiGo.Logic;
using SushiGo.Logic.Cards;
using SushiGo.Logic.Matches;

namespace SushiGo.Server.Tests.Logic.Matches
{
    [TestClass]
    public class MatchTests
    {
        [TestMethod]
        [DataRow(2, 10)]
        [DataRow(3, 9)]
        [DataRow(4, 8)]
        public void StartRound_PlayerCount_DealsRuleHandSize(int playerCount, int expectedHandSize)
        {
            Match match = TestMatches.CreateMatch(playerCount, GameRules.MinRoundsPerMatch);

            match.StartRound();

            Assert.IsTrue(Enumerable.Range(TestMatches.FirstSeatId, playerCount)
                .All(profileId => match.GetHand(profileId).Count == expectedHandSize));
        }

        [TestMethod]
        public void GetHand_UnknownPlayer_ReturnsEmptyHand()
        {
            Match match = TestMatches.CreateStartedMatch(2);

            List<Card> hand = match.GetHand(99);

            Assert.AreEqual(0, hand.Count);
        }

        [TestMethod]
        public void TrySelectCard_CardNotInHand_ReturnsFalse()
        {
            Match match = TestMatches.CreateStartedMatch(2);

            bool isSelected = match.TrySelectCard(TestMatches.FirstSeatId, "Chopsticks");

            Assert.IsFalse(isSelected);
        }

        [TestMethod]
        public void TrySelectCard_CardInHand_ReturnsTrue()
        {
            Match match = TestMatches.CreateStartedMatch(2);
            string cardKey = match.GetHand(TestMatches.FirstSeatId)[0].Key;

            bool isSelected = match.TrySelectCard(TestMatches.FirstSeatId, cardKey);

            Assert.IsTrue(isSelected);
        }

        [TestMethod]
        public void TrySelectCard_AwayPlayer_ReturnsFalse()
        {
            Match match = TestMatches.CreateStartedMatch(2);
            string cardKey = match.GetHand(TestMatches.FirstSeatId)[0].Key;
            match.TryMarkAway(TestMatches.FirstSeatId);

            bool isSelected = match.TrySelectCard(TestMatches.FirstSeatId, cardKey);

            Assert.IsFalse(isSelected);
        }

        [TestMethod]
        public void TryClearSelection_ReadyPlayer_LeavesTurnIncomplete()
        {
            Match match = TestMatches.CreateStartedMatch(2);
            TestMatches.SelectFirstCard(match, TestMatches.FirstSeatId);
            TestMatches.SelectFirstCard(match, TestMatches.SecondSeatId);

            match.TryClearSelection(TestMatches.FirstSeatId);

            Assert.IsFalse(match.IsTurnComplete);
        }

        [TestMethod]
        public void TryClearSelection_PlayerNotReady_ReturnsFalse()
        {
            Match match = TestMatches.CreateStartedMatch(2);

            bool isCleared = match.TryClearSelection(TestMatches.FirstSeatId);

            Assert.IsFalse(isCleared);
        }

        [TestMethod]
        public void TryMarkAway_ConnectedPlayer_ReducesConnectedPlayerCount()
        {
            Match match = TestMatches.CreateStartedMatch(3);

            match.TryMarkAway(TestMatches.ThirdSeatId);

            Assert.AreEqual(2, match.ConnectedPlayerCount);
        }

        [TestMethod]
        public void TryMarkAway_AlreadyAwayPlayer_ReturnsFalse()
        {
            Match match = TestMatches.CreateStartedMatch(3);
            match.TryMarkAway(TestMatches.ThirdSeatId);

            bool isMarked = match.TryMarkAway(TestMatches.ThirdSeatId);

            Assert.IsFalse(isMarked);
        }

        [TestMethod]
        public void IsTurnComplete_OnePlayerNotReady_ReturnsFalse()
        {
            Match match = TestMatches.CreateStartedMatch(2);
            TestMatches.SelectFirstCard(match, TestMatches.FirstSeatId);

            bool isTurnComplete = match.IsTurnComplete;

            Assert.IsFalse(isTurnComplete);
        }

        [TestMethod]
        public void IsTurnComplete_OnlyAwayPlayerNotReady_ReturnsTrue()
        {
            Match match = TestMatches.CreateStartedMatch(2);
            TestMatches.SelectFirstCard(match, TestMatches.FirstSeatId);
            match.TryMarkAway(TestMatches.SecondSeatId);

            bool isTurnComplete = match.IsTurnComplete;

            Assert.IsTrue(isTurnComplete);
        }

        [TestMethod]
        public void IsLastCard_OneCardLeftInEachHand_ReturnsTrue()
        {
            Match match = TestMatches.CreateStartedMatch(2);
            TestMatches.PlayTurns(match, GameRules.TwoPlayerHandSize - 1);

            bool isLastCard = match.IsLastCard;

            Assert.IsTrue(isLastCard);
        }

        [TestMethod]
        public void TryResolveTurn_SelectedCard_PlaysThatCard()
        {
            Match match = TestMatches.CreateStartedMatch(2);
            Card selectedCard = match.GetHand(TestMatches.FirstSeatId)[0];
            match.TrySelectCard(TestMatches.FirstSeatId, selectedCard.Key);

            match.TryResolveTurn(match.TurnNumber, out List<PlayedCard> playedCards);

            Assert.AreSame(selectedCard, playedCards[0].Card);
        }

        [TestMethod]
        public void TryResolveTurn_NoSelection_PlaysACardFromTheHand()
        {
            Match match = TestMatches.CreateStartedMatch(2);
            List<Card> handBefore = match.GetHand(TestMatches.SecondSeatId);

            match.TryResolveTurn(match.TurnNumber, out List<PlayedCard> playedCards);

            CollectionAssert.Contains(handBefore, playedCards[1].Card);
        }

        [TestMethod]
        public void TryResolveTurn_ThreePlayers_PassesEachHandToTheNextSeat()
        {
            Match match = TestMatches.CreateStartedMatch(3);
            List<string> firstSeatHand = TestMatches.ReadHand(match, TestMatches.FirstSeatId);
            List<string> thirdSeatHand = TestMatches.ReadHand(match, TestMatches.ThirdSeatId);
            TestMatches.SelectFirstCard(match, TestMatches.FirstSeatId);
            TestMatches.SelectFirstCard(match, TestMatches.ThirdSeatId);

            match.TryResolveTurn(match.TurnNumber, out List<PlayedCard> _);

            CollectionAssert.AreEqual(
                firstSeatHand.Skip(1).ToList(),
                TestMatches.ReadHand(match, TestMatches.SecondSeatId));
            CollectionAssert.AreEqual(
                thirdSeatHand.Skip(1).ToList(),
                TestMatches.ReadHand(match, TestMatches.FirstSeatId));
        }

        [TestMethod]
        public void TryResolveTurn_TurnAlreadyResolved_ReturnsFalse()
        {
            Match match = TestMatches.CreateStartedMatch(2);
            int firstTurnNumber = match.TurnNumber;
            match.TryResolveTurn(firstTurnNumber, out List<PlayedCard> _);

            bool isResolved = match.TryResolveTurn(firstTurnNumber, out List<PlayedCard> _);

            Assert.IsFalse(isResolved);
        }

        [TestMethod]
        public void TryResolveTurn_RoundOver_ReturnsFalse()
        {
            Match match = TestMatches.CreateStartedMatch(2);
            TestMatches.PlayTurns(match, GameRules.TwoPlayerHandSize);

            bool isResolved = match.TryResolveTurn(match.TurnNumber, out List<PlayedCard> _);

            Assert.IsFalse(isResolved);
        }

        [TestMethod]
        public void TryResolveTurn_LastTurnOfTheRound_EmptiesEveryHand()
        {
            Match match = TestMatches.CreateStartedMatch(2);
            TestMatches.PlayTurns(match, GameRules.TwoPlayerHandSize - 1);

            match.TryResolveTurn(match.TurnNumber, out List<PlayedCard> _);

            Assert.IsTrue(match.IsRoundOver);
        }

        [TestMethod]
        public void ScoreRound_FinishedRound_CountsPlayedPuddings()
        {
            Match match = TestMatches.CreateStartedMatch(2);
            List<PlayedCard> playedCards = TestMatches.PlayTurns(match, GameRules.TwoPlayerHandSize);
            int puddingsPlayed = playedCards.Count(played => played.Username == "player1"
                && played.Card.Type == CardType.Pudding);

            List<RoundScore> scores = match.ScoreRound();

            Assert.AreEqual(puddingsPlayed, scores[0].PuddingCount);
        }

        [TestMethod]
        public void ScoreRound_SecondRound_AddsRoundPointsToTotal()
        {
            Match match = TestMatches.CreateMatch(2, GameRules.MaxRoundsPerMatch);
            match.StartRound();
            TestMatches.PlayTurns(match, GameRules.TwoPlayerHandSize);
            int firstRoundPoints = match.ScoreRound()[0].RoundPoints;
            match.StartRound();
            TestMatches.PlayTurns(match, GameRules.TwoPlayerHandSize);

            RoundScore secondRoundScore = match.ScoreRound()[0];

            Assert.AreEqual(firstRoundPoints + secondRoundScore.RoundPoints, secondRoundScore.TotalPoints);
        }

        [TestMethod]
        public void ScoreRound_LastRound_EndsMatch()
        {
            Match match = TestMatches.CreateStartedMatch(2);
            TestMatches.PlayTurns(match, GameRules.TwoPlayerHandSize);

            match.ScoreRound();

            Assert.IsTrue(match.IsMatchOver);
        }

        [TestMethod]
        public void ScoreRound_EarlierRound_KeepsMatchGoing()
        {
            Match match = TestMatches.CreateMatch(2, GameRules.MaxRoundsPerMatch);
            match.StartRound();
            TestMatches.PlayTurns(match, GameRules.TwoPlayerHandSize);

            match.ScoreRound();

            Assert.IsFalse(match.IsMatchOver);
        }

        [TestMethod]
        public void FinishMatch_CompletedMatch_PutsAWinnerFirst()
        {
            Match match = TestMatches.CreateStartedMatch(3);
            TestMatches.PlayTurns(match, GameRules.ThreePlayerHandSize);
            match.ScoreRound();

            List<MatchStanding> standings = match.FinishMatch();

            Assert.AreEqual(1, standings[0].Placement);
            Assert.IsTrue(standings[0].IsWinner);
        }

        [TestMethod]
        public void FinishMatch_CompletedMatch_KeepsEachProfileId()
        {
            Match match = TestMatches.CreateStartedMatch(3);
            TestMatches.PlayTurns(match, GameRules.ThreePlayerHandSize);
            match.ScoreRound();

            List<MatchStanding> standings = match.FinishMatch();

            CollectionAssert.AreEquivalent(
                new[] { TestMatches.FirstSeatId, TestMatches.SecondSeatId, TestMatches.ThirdSeatId },
                standings.Select(standing => standing.ProfileId).ToArray());
        }
    }
}
