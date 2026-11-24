using System.Windows.Media.Imaging;

namespace SushiGo.Client.Views.Match
{
    public class HandCard
    {
        public HandCard(string root, string name, BitmapImage artwork, bool isSelected)
        {
            Root = root;
            Name = name;
            Artwork = artwork;
            IsSelected = isSelected;
        }

        public string Root { get; }

        public string Name { get; }

        public BitmapImage Artwork { get; }

        public bool IsSelected { get; }
    }
}
