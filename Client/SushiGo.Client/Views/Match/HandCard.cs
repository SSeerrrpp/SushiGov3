using System.Windows.Media.Imaging;

namespace SushiGo.Client.Views.Match
{
    public class HandCard
    {
        public HandCard(string key, string name, BitmapImage artwork, bool isSelected)
        {
            Key = key;
            Name = name;
            Artwork = artwork;
            IsSelected = isSelected;
        }

        public string Key { get; }

        public string Name { get; }

        public BitmapImage Artwork { get; }

        public bool IsSelected { get; }
    }
}
