using System;
using System.Collections.Generic;
using System.Linq;
using SushiGo.Logic.Cards;

namespace SushiGo.Logic.Matches
{
    internal class MatchPlayer
    {
        private readonly List<Card> hand = new List<Card>();

        private readonly List<Card> playedThisRound = new List<Card>();

        private readonly List<int> roundPoints = new List<int>();

        public MatchPlayer(int profileId, string username)
        {
            ProfileId = profileId;
            Username = username;
        }

        public int ProfileId { get; }

        public string Username { get; }

        public IReadOnlyList<Card> Hand => hand;

        public IReadOnlyList<Card> PlayedThisRound => playedThisRound;

        public IReadOnlyList<int> RoundPoints => roundPoints;

        public Card SelectedCard { get; private set; }

        public int PuddingCount { get; private set; }

        public bool IsAway { get; private set; }

        public bool IsReady => SelectedCard != null;

        public int TotalRoundPoints => roundPoints.Sum();

        public bool TrySelect(string cardKey)
        {
            Card card = hand.FirstOrDefault(handCard => handCard.Key == cardKey);

            if (card == null)
            {
                return false;
            }

            SelectedCard = card;
            return true;
        }

        public void ClearSelection()
        {
            SelectedCard = null;
        }

        public void MarkAway()
        {
            IsAway = true;
        }

        public void ReceiveHand(IEnumerable<Card> newHand)
        {
            hand.Clear();
            hand.AddRange(newHand);
        }

        public List<Card> TakeHand()
        {
            List<Card> takenHand = new List<Card>(hand);
            hand.Clear();
            return takenHand;
        }

        public Card PlaySelectedOrRandom(Random random)
        {
            Card playedCard = SelectedCard ?? hand[random.Next(hand.Count)];
            hand.Remove(playedCard);
            playedThisRound.Add(playedCard);
            SelectedCard = null;
            return playedCard;
        }

        public void FinishRound(int points)
        {
            roundPoints.Add(points);
            PuddingCount += MatchScoring.CountPuddings(playedThisRound);
            playedThisRound.Clear();
        }
    }
}
