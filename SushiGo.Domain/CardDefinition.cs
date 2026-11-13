namespace SushiGo.Domain
{
    public sealed class CardDefinition
    {
        public CardDefinition(string root, int defaultQuantity)
        {
            Root = root;
            DefaultQuantity = defaultQuantity;
        }

        public string Root { get; }

        public int DefaultQuantity { get; }
    }
}
