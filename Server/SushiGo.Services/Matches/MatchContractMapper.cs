using System.Collections.Generic;
using System.Linq;
using SushiGo.Logic.Matches;
using SushiGo.Services.Contracts;
using SushiGo.Services.Rooms;

namespace SushiGo.Services.Matches
{
    public static class MatchContractMapper
    {
        public static MatchSetup ToMatchSetup(Match match)
        {
            return new MatchSetup
            {
                Players = match.SeatedPlayers.Select(RoomContractMapper.ToRoomPlayer).ToList(),
                TotalRounds = match.TotalRounds,
                TurnTimeSeconds = match.TurnTimeSeconds
            };
        }

        public static TurnState ToTurnState(Match match, int profileId, int secondsLeft)
        {
            return new TurnState
            {
                RoundNumber = match.RoundNumber,
                TurnNumber = match.TurnNumber,
                Hand = match.GetHand(profileId).Select(card => card.Root).ToList(),
                SecondsLeft = secondsLeft,
                IsLastCard = match.IsLastCard
            };
        }

        public static List<RevealedCard> ToRevealedCards(IEnumerable<PlayedCard> playedCards)
        {
            return playedCards
                .Select(played => new RevealedCard { Username = played.Username, CardRoot = played.Card.Root })
                .ToList();
        }

        public static RoundResult ToRoundResult(int roundNumber, IEnumerable<RoundScore> scores)
        {
            return new RoundResult
            {
                RoundNumber = roundNumber,
                Scores = scores.Select(ToPlayerRoundScore).ToList()
            };
        }

        public static MatchResult ToMatchResult(IEnumerable<MatchStanding> standings)
        {
            return new MatchResult
            {
                Players = standings.Select(ToPlayerMatchResult).ToList()
            };
        }

        private static PlayerRoundScore ToPlayerRoundScore(RoundScore score)
        {
            return new PlayerRoundScore
            {
                Username = score.Username,
                RoundPoints = score.RoundPoints,
                TotalPoints = score.TotalPoints,
                PuddingCount = score.PuddingCount
            };
        }

        private static PlayerMatchResult ToPlayerMatchResult(MatchStanding standing)
        {
            return new PlayerMatchResult
            {
                Username = standing.Username,
                Placement = standing.Placement,
                TotalPoints = standing.TotalPoints,
                RoundPoints = standing.RoundPoints.ToList(),
                PuddingPoints = standing.PuddingPoints,
                PuddingCount = standing.PuddingCount,
                IsWinner = standing.IsWinner
            };
        }
    }
}
