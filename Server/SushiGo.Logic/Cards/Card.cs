using SushiGo.Domain;

namespace SushiGo.Logic.Cards
{
    public sealed class Card
    {
        public Card(string key, CardType type, int value, int copies)
        {
            Key = key;
            Type = type;
            Value = value;
            Copies = copies;
        }

        public string Key { get; }

        public CardType Type { get; }

        public int Value { get; }

        public int Copies { get; }
    }
}
