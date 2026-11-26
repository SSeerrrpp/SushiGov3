using System;
using System.Windows.Media.Imaging;
using SushiGo.Client.Properties;

namespace SushiGo.Client.Views.Shared
{
    public static class CardResources
    {
        private const string NameKeySuffix = "CardName";
        private const string DescriptionKeySuffix = "CardDescription";
        private const string ArtworkFolderUri = "pack://application:,,,/Resources/Images/CardArtwork/";
        private const string ArtworkExtension = ".jpeg";
        private const int ArtworkDecodeWidth = 400;

        public static string GetName(string root)
        {
            return Strings.ResourceManager.GetString(root + NameKeySuffix, Strings.Culture);
        }

        public static string GetDescription(string root)
        {
            return Strings.ResourceManager.GetString(root + DescriptionKeySuffix, Strings.Culture);
        }

        public static BitmapImage GetArtwork(string root)
        {
            BitmapImage artwork = new BitmapImage();
            artwork.BeginInit();
            artwork.UriSource = new Uri(ArtworkFolderUri + root + ArtworkExtension);
            artwork.DecodePixelWidth = ArtworkDecodeWidth;
            artwork.CacheOption = BitmapCacheOption.OnLoad;
            artwork.EndInit();
            artwork.Freeze();
            return artwork;
        }
    }
}
