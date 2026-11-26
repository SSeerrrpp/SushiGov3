using System;
using System.Collections.Generic;
using System.Linq;
using SushiGo.Logic.Cards;

namespace SushiGo.Logic.Matches
{
    internal class MatchPlayer
    {
        private readonly List<CardDefinition> hand = new List<CardDefinition>();

        private readonly List<CardDefinition> playedThisRound = new List<CardDefinition>();

        private readonly List<int> roundPoints = new List<int>();

        public MatchPlayer(int profileId, string username)
        {
            ProfileId = profileId;
            Username = username;
        }

        public int ProfileId { get; }

        public string Username { get; }

        public IReadOnlyList<CardDefinition> Hand => hand;

        public IReadOnlyList<CardDefinition> PlayedThisRound => playedThisRound;

        public IReadOnlyList<int> RoundPoints => roundPoints;

        public CardDefinition SelectedCard { get; private set; }

        public int PuddingCount { get; private set; }

        public bool IsAway { get; private set; }

        public bool IsReady => SelectedCard != null;

        public int TotalRoundPoints => roundPoints.Sum();

        public bool TrySelect(string cardRoot)
        {
            CardDefinition card = hand.FirstOrDefault(handCard => handCard.Root == cardRoot);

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

        public void ReceiveHand(IEnumerable<CardDefinition> newHand)
        {
            hand.Clear();
            hand.AddRange(newHand);
        }

        public List<CardDefinition> TakeHand()
        {
            List<CardDefinition> takenHand = new List<CardDefinition>(hand);
            hand.Clear();
            return takenHand;
        }

        public CardDefinition PlaySelectedOrRandom(Random random)
        {
            CardDefinition playedCard = SelectedCard ?? hand[random.Next(hand.Count)];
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
