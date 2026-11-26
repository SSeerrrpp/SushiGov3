using SushiGo.Logic.Cards;

namespace SushiGo.Logic.Matches
{
    public class PlayedCard
    {
        public PlayedCard(string username, CardDefinition card)
        {
            Username = username;
            Card = card;
        }

        public string Username { get; }

        public CardDefinition Card { get; }
    }
}
