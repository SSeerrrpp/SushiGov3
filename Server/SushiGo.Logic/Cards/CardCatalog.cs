using System.Collections.Generic;
using System.Linq;
using SushiGo.Domain;

namespace SushiGo.Logic.Cards
{
    public static class CardCatalog
    {
        public static IReadOnlyList<Card> Cards { get; } = new List<Card>
        {
            new Card("EggNigiri", CardType.Nigiri, 1, 5),
            new Card("SalmonNigiri", CardType.Nigiri, 2, 10),
            new Card("SquidNigiri", CardType.Nigiri, 3, 5),
            new Card("Tempura", CardType.Tempura, 0, 14),
            new Card("Sashimi", CardType.Sashimi, 0, 14),
            new Card("Dumpling", CardType.Dumpling, 0, 14),
            new Card("MakiRoll1", CardType.MakiRoll, 1, 6),
            new Card("MakiRoll2", CardType.MakiRoll, 2, 12),
            new Card("MakiRoll3", CardType.MakiRoll, 3, 8),
            new Card("Pudding", CardType.Pudding, 0, 10),
            new Card("Wasabi", CardType.Wasabi, 0, 6)
        }.AsReadOnly();

        public static Card FindByKey(string key)
        {
            return Cards.FirstOrDefault(card => card.Key == key);
        }
    }
}
