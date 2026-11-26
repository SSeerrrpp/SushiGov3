using System;
using System.Collections.Generic;
using System.Linq;
using SushiGo.Logic;
using SushiGo.Logic.Accounts;
using SushiGo.Logic.Matches;

namespace SushiGo.Server.Tests.Logic.Matches
{
    internal static class TestMatches
    {
        public const int FirstSeatId = 1;

        public const int SecondSeatId = 2;

        public const int ThirdSeatId = 3;

        private const string RoomCode = "TEST01";

        private const int RandomSeed = 2026;

        private const string FavoriteColor = "#2A9D8F";

        private const byte AvatarId = 1;

        public static Match CreateMatch(int playerCount, int totalRounds)
        {
            List<Player> players = Enumerable.Range(FirstSeatId, playerCount)
                .Select(profileId => new Player(profileId, $"player{profileId}", FavoriteColor, AvatarId))
                .ToList();

            MatchOptions options = new MatchOptions(totalRounds, GameRules.DefaultTurnTimeSeconds);

            return new Match(RoomCode, players, options, new Random(RandomSeed));
        }

        public static Match CreateStartedMatch(int playerCount)
        {
            Match match = CreateMatch(playerCount, GameRules.MinRoundsPerMatch);
            match.StartRound();
            return match;
        }

        public static bool SelectFirstCard(Match match, int profileId)
        {
            return match.TrySelectCard(profileId, match.GetHand(profileId)[0].Root);
        }

        public static List<PlayedCard> PlayTurns(Match match, int turns)
        {
            List<PlayedCard> allPlayedCards = new List<PlayedCard>();

            for (int turn = 0; turn < turns; turn++)
            {
                match.TryResolveTurn(match.TurnNumber, out List<PlayedCard> playedCards);
                allPlayedCards.AddRange(playedCards);
            }

            return allPlayedCards;
        }

        public static List<string> ReadHand(Match match, int profileId)
        {
            return match.GetHand(profileId).Select(card => card.Root).ToList();
        }
    }
}
