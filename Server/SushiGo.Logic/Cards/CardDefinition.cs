using SushiGo.Domain;

namespace SushiGo.Logic.Cards
{
    public sealed class CardDefinition
    {
        public CardDefinition(string root, CardType type, int value, int defaultQuantity)
        {
            Root = root;
            Type = type;
            Value = value;
            DefaultQuantity = defaultQuantity;
        }

        public string Root { get; }

        public CardType Type { get; }

        public int Value { get; }

        public int DefaultQuantity { get; }
    }
}
