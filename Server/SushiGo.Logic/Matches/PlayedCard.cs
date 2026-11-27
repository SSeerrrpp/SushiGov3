using SushiGo.Logic.Cards;

namespace SushiGo.Logic.Matches
{
    public class PlayedCard
    {
        public PlayedCard(string username, Card card)
        {
            Username = username;
            Card = card;
        }

        public string Username { get; }

        public Card Card { get; }
    }
}
