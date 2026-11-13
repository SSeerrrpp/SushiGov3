using System.Collections.Generic;

namespace SushiGo.Domain
{
    public static class CardCatalog
    {
        public static IReadOnlyList<CardDefinition> Cards { get; } = new List<CardDefinition>
        {
            new CardDefinition("EggNigiri", 5),
            new CardDefinition("SalmonNigiri", 10),
            new CardDefinition("SquidNigiri", 5),
            new CardDefinition("Tempura", 14),
            new CardDefinition("Sashimi", 14),
            new CardDefinition("Dumpling", 14),
            new CardDefinition("MakiRoll1", 6),
            new CardDefinition("MakiRoll2", 12),
            new CardDefinition("MakiRoll3", 8),
            new CardDefinition("Pudding", 10),
            new CardDefinition("Wasabi", 6)
        }.AsReadOnly();
    }
}
