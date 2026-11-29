using System;
using System.Collections.Generic;
using System.Linq;
using SushiGo.Logic.Accounts;
using SushiGo.Logic.Cards;

namespace SushiGo.Logic.Matches
{
    public class Match
    {
        private readonly object matchLock = new object();

        private readonly List<Player> seatedPlayers;

        private readonly List<MatchPlayer> players;

        private readonly Deck deck;

        private readonly Random random;

        private int roundNumber;

        private int turnNumber;

        private bool isMatchOver;

        public Match(string roomCode, IReadOnlyList<Player> seatedPlayers, MatchOptions options, Random random)
        {
            RoomCode = roomCode;
            this.seatedPlayers = new List<Player>(seatedPlayers);
            players = seatedPlayers
                .Select(player => new MatchPlayer(player.ProfileId, player.Username)) // Reemplazar
                .ToList();
            TotalRounds = options.TotalRounds;
            TurnTimeSeconds = options.TurnTimeSeconds;
            this.random = random; // renombrar
            deck = new Deck(CardCatalog.Cards, random);
            deck.Shuffle();
        }

        public string RoomCode { get; }

        public int TotalRounds { get; }

        public int TurnTimeSeconds { get; }

        public IReadOnlyList<Player> SeatedPlayers => seatedPlayers;

        public int RoundNumber => ReadLocked(() => roundNumber);

        public int TurnNumber => ReadLocked(() => turnNumber);

        public bool IsMatchOver => ReadLocked(() => isMatchOver);

        public int ConnectedPlayerCount => ReadLocked(() => players.Count(player => !player.IsAway));

        public bool IsTurnComplete => ReadLocked(() => players
            .Where(player => !player.IsAway)
            .All(player => player.IsReady));

        public bool IsLastCard => ReadLocked(() => players[0].Hand.Count == 1);

        public bool IsRoundOver => ReadLocked(() => players.All(player => player.Hand.Count == 0));

        public void StartRound()
        {
            lock (matchLock)
            {
                roundNumber++;
                turnNumber = 1;
                int handSize = GetHandSize(players.Count);

                foreach (MatchPlayer player in players)
                {
                    player.ReceiveHand(deck.Draw(handSize));
                }
            }
        }

        public List<Card> GetHand(int profileId)
        {
            lock (matchLock)
            {
                MatchPlayer player = FindPlayer(profileId);

                return player == null ? new List<Card>() : new List<Card>(player.Hand);
            }
        }

        public bool TrySelectCard(int profileId, string cardKey)
        {
            lock (matchLock)
            {
                MatchPlayer player = FindPlayer(profileId);

                return player != null && !player.IsAway && player.TrySelect(cardKey);
            }
        }

        public bool TryClearSelection(int profileId)
        {
            lock (matchLock)
            {
                MatchPlayer player = FindPlayer(profileId);

                if (player == null || !player.IsReady)
                {
                    return false;
                }

                player.ClearSelection();
                return true;
            }
        }

        public bool TryMarkAway(int profileId)
        {
            lock (matchLock)
            {
                MatchPlayer player = FindPlayer(profileId);

                if (player == null || player.IsAway)
                {
                    return false;
                }

                player.MarkAway();
                return true;
            }
        }

        public bool TryResolveTurn(int expectedTurnNumber, out List<PlayedCard> playedCards)
        {
            lock (matchLock)
            {
                playedCards = new List<PlayedCard>();

                if (expectedTurnNumber != turnNumber || players[0].Hand.Count == 0)
                {
                    return false;
                }

                playedCards = players
                    .Select(player => new PlayedCard(player.Username, player.PlaySelectedOrRandom(random)))
                    .ToList();
                PassHands();
                turnNumber++;
                return true;
            }
        }

        public List<RoundScore> ScoreRound()
        {
            lock (matchLock)
            {
                List<int> makiPoints = MatchScoring.ScoreMaki(
                    players.Select(player => MatchScoring.CountMakiRolls(player.PlayedThisRound)).ToList());

                for (int index = 0; index < players.Count; index++)
                {
                    int cardPoints = MatchScoring.ScoreRoundCards(players[index].PlayedThisRound);
                    players[index].FinishRound(cardPoints + makiPoints[index]);
                }

                isMatchOver = roundNumber >= TotalRounds;
                return players.Select(CreateRoundScore).ToList();
            }
        }

        public List<MatchStanding> FinishMatch()
        {
            lock (matchLock)
            {
                List<int> puddings = players.Select(player => player.PuddingCount).ToList();
                List<int> puddingPoints = MatchScoring.ScorePudding(puddings);
                List<int> totals = players
                    .Select((player, index) => player.TotalRoundPoints + puddingPoints[index])
                    .ToList();
                List<int> placements = MatchScoring.FindPlacements(totals, puddings);
                List<bool> winners = MatchScoring.FindWinners(totals, puddings);

                return Enumerable.Range(0, players.Count)
                    .Select(index => new MatchStanding
                    {
                        ProfileId = players[index].ProfileId,
                        Username = players[index].Username,
                        RoundPoints = players[index].RoundPoints.ToList(),
                        PuddingCount = puddings[index],
                        PuddingPoints = puddingPoints[index],
                        TotalPoints = totals[index],
                        Placement = placements[index],
                        IsWinner = winners[index]
                    })
                    .OrderBy(standing => standing.Placement)
                    .ToList();
            }
        }

        private static int GetHandSize(int playerCount)
        {
            if (playerCount <= GameRules.MinPlayersPerRoom)
            {
                return GameRules.TwoPlayerHandSize;
            }

            if (playerCount >= GameRules.MaxPlayersPerRoom)
            {
                return GameRules.FourPlayerHandSize;
            }

            return GameRules.ThreePlayerHandSize;
        }

        private static RoundScore CreateRoundScore(MatchPlayer player)
        {
            return new RoundScore
            {
                Username = player.Username,
                RoundPoints = player.RoundPoints.Last(),
                TotalPoints = player.TotalRoundPoints,
                PuddingCount = player.PuddingCount
            };
        }

        private TValue ReadLocked<TValue>(Func<TValue> read)
        {
            lock (matchLock)
            {
                return read();
            }
        }

        private MatchPlayer FindPlayer(int profileId)
        {
            return players.FirstOrDefault(player => player.ProfileId == profileId);
        }

        private void PassHands()
        {
            List<List<Card>> passedHands = players.Select(player => player.TakeHand()).ToList();

            for (int index = 0; index < players.Count; index++)
            {
                int nextIndex = (index + 1) % players.Count;
                players[nextIndex].ReceiveHand(passedHands[index]);
            }
        }
    }
}
