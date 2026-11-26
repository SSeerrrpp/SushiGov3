using System.Collections.Generic;
using System.Linq;
using System.Windows.Media.Imaging;
using SushiGo.Client.Properties;
using SushiGo.Client.SushiGoServer;
using SushiGo.Client.Views.Shared;

namespace SushiGo.Client.Views.Match
{
    public class MatchBoard
    {
        private const int FirstTurnNumber = 1;

        private readonly List<MatchSeat> seats;

        private readonly List<string> hand = new List<string>();

        private readonly Dictionary<string, BitmapImage> artworkByRoot = new Dictionary<string, BitmapImage>();

        private string selectedRoot;

        public MatchBoard(MatchSetup setup)
        {
            TotalRounds = setup.TotalRounds;
            TurnTimeSeconds = setup.TurnTimeSeconds;
            seats = setup.Players.Select(player => new MatchSeat(player.Username)).ToList();
        }

        public int TotalRounds { get; }

        public int TurnTimeSeconds { get; }

        public int RoundNumber { get; private set; }

        public int TurnNumber { get; private set; }

        public IReadOnlyList<MatchSeat> Seats => seats;

        public static List<string> CreateRoundScoreLines(RoundResult result)
        {
            return result.Scores
                .Select(score => string.Format(
                    Strings.RoundScoreLineText,
                    score.Username,
                    score.RoundPoints,
                    score.TotalPoints))
                .ToList();
        }

        public static List<string> CreateResultLines(MatchResult result)
        {
            return result.Players
                .OrderBy(player => player.Placement)
                .Select(CreateResultLine)
                .ToList();
        }

        public void StartTurn(TurnState turn)
        {
            RoundNumber = turn.RoundNumber;
            TurnNumber = turn.TurnNumber;
            hand.Clear();
            hand.AddRange(turn.Hand);
            selectedRoot = null;

            foreach (MatchSeat seat in seats)
            {
                seat.IsReady = false;

                if (turn.TurnNumber == FirstTurnNumber)
                {
                    seat.ClearPlayedCards();
                }
            }
        }

        public bool IsSelected(string cardRoot)
        {
            return cardRoot == selectedRoot;
        }

        public void Select(string cardRoot)
        {
            selectedRoot = cardRoot;
        }

        public void ClearSelection()
        {
            selectedRoot = null;
        }

        public void SetReady(string username, bool isReady)
        {
            MatchSeat seat = FindSeat(username);

            if (seat != null)
            {
                seat.IsReady = isReady;
            }
        }

        public void MarkAway(string username)
        {
            MatchSeat seat = FindSeat(username);

            if (seat != null)
            {
                seat.IsAway = true;
            }
        }

        public void RevealCards(IEnumerable<RevealedCard> cards)
        {
            foreach (RevealedCard card in cards)
            {
                FindSeat(card.Username)?.AddPlayedCard(GetArtwork(card.CardRoot));
            }
        }

        public void ApplyRoundScores(RoundResult result)
        {
            foreach (PlayerRoundScore score in result.Scores)
            {
                MatchSeat seat = FindSeat(score.Username);

                if (seat != null)
                {
                    seat.TotalPoints = score.TotalPoints;
                    seat.PuddingCount = score.PuddingCount;
                }
            }
        }

        public List<HandCard> CreateHandCards()
        {
            return hand
                .Select(root => new HandCard(root, CardResources.GetName(root), GetArtwork(root), IsSelected(root)))
                .ToList();
        }

        public string CreateRoundText()
        {
            return string.Format(Strings.RoundTurnText, RoundNumber, TotalRounds, TurnNumber);
        }

        public string CreateSettingsText()
        {
            return string.Format(Strings.MatchSettingsText, TotalRounds, TurnTimeSeconds);
        }

        private static string CreateResultLine(PlayerMatchResult player)
        {
            string lineFormat = player.IsWinner ? Strings.WinnerResultLineText : Strings.ResultLineText;
            string roundPoints = string.Join(Strings.ListSeparatorText, player.RoundPoints);

            return string.Format(
                lineFormat,
                player.Placement,
                player.Username,
                player.TotalPoints,
                roundPoints,
                player.PuddingPoints);
        }

        private MatchSeat FindSeat(string username)
        {
            return seats.FirstOrDefault(seat => seat.Username == username);
        }

        private BitmapImage GetArtwork(string cardRoot)
        {
            if (!artworkByRoot.TryGetValue(cardRoot, out BitmapImage artwork))
            {
                artwork = CardResources.GetArtwork(cardRoot);
                artworkByRoot.Add(cardRoot, artwork);
            }

            return artwork;
        }
    }
}
