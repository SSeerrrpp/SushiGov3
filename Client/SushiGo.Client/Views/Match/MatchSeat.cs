using System.Collections.Generic;
using System.Windows.Media.Imaging;
using SushiGo.Client.Properties;

namespace SushiGo.Client.Views.Match
{
    public class MatchSeat
    {
        private readonly List<BitmapImage> playedArtwork = new List<BitmapImage>();

        public MatchSeat(string username)
        {
            Username = username;
        }

        public string Username { get; }

        public bool IsReady { get; set; }

        public bool IsAway { get; set; }

        public int TotalPoints { get; set; }

        public int PuddingCount { get; set; }

        public IReadOnlyList<BitmapImage> PlayedArtwork => playedArtwork;

        public string StatusText => IsAway ? Strings.AwayText : IsReady ? Strings.ReadyText : string.Empty;

        public string ScoreText => string.Format(Strings.SeatScoreText, TotalPoints, PuddingCount);

        public void AddPlayedCard(BitmapImage artwork)
        {
            playedArtwork.Add(artwork);
        }

        public void ClearPlayedCards()
        {
            playedArtwork.Clear();
        }
    }
}
