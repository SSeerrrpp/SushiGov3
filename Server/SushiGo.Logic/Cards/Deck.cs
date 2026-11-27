using System;
using System.Collections.Generic;

namespace SushiGo.Logic.Cards
{
    public sealed class Deck
    {
        private readonly List<Card> cards = new List<Card>();
        private readonly Random random;

        public Deck(IEnumerable<Card> catalog, Random random)
        {
            this.random = random;

            foreach (Card card in catalog)
            {
                for (int copy = 0; copy < card.Copies; copy++)
                {
                    cards.Add(card);
                }
            }
        }

        public int Count => cards.Count;

        public void Shuffle()
        {
            for (int index = cards.Count - 1; index > 0; index--)
            {
                int swapIndex = random.Next(index + 1);
                Card swappedCard = cards[index];
                cards[index] = cards[swapIndex];
                cards[swapIndex] = swappedCard;
            }
        }

        public List<Card> Draw(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            int drawnAmount = Math.Min(amount, cards.Count);
            List<Card> drawnCards = cards.GetRange(0, drawnAmount);
            cards.RemoveRange(0, drawnAmount);
            return drawnCards;
        }

        public void Return(IEnumerable<Card> returnedCards)
        {
            cards.AddRange(returnedCards);
        }
    }
}
