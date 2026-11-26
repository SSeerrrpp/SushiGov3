using System.Collections.Generic;
using System.Linq;
using SushiGo.Domain;

namespace SushiGo.Logic.Cards
{
    public static class CardCatalog
    {
        public static IReadOnlyList<CardDefinition> Cards { get; } = new List<CardDefinition>
        {
            new CardDefinition("EggNigiri", CardType.Nigiri, 1, 5),
            new CardDefinition("SalmonNigiri", CardType.Nigiri, 2, 10),
            new CardDefinition("SquidNigiri", CardType.Nigiri, 3, 5),
            new CardDefinition("Tempura", CardType.Tempura, 0, 14),
            new CardDefinition("Sashimi", CardType.Sashimi, 0, 14),
            new CardDefinition("Dumpling", CardType.Dumpling, 0, 14),
            new CardDefinition("MakiRoll1", CardType.MakiRoll, 1, 6),
            new CardDefinition("MakiRoll2", CardType.MakiRoll, 2, 12),
            new CardDefinition("MakiRoll3", CardType.MakiRoll, 3, 8),
            new CardDefinition("Pudding", CardType.Pudding, 0, 10),
            new CardDefinition("Wasabi", CardType.Wasabi, 0, 6)
        }.AsReadOnly();

        public static CardDefinition FindByRoot(string root)
        {
            return Cards.FirstOrDefault(card => card.Root == root);
        }
    }
}
