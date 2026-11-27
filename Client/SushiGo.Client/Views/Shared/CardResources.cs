using System;
using System.Windows.Media.Imaging;
using SushiGo.Client.Properties;

namespace SushiGo.Client.Views.Shared
{
    public static class CardResources
    {
        private const string NameKeySuffix = "CardName";
        private const string DescriptionKeySuffix = "CardDescription";
        private const string ArtworkFolderUri =
            "pack://application:,,,/SushiGo.Client;component/Resources/Images/CardArtwork/";
        private const string ArtworkExtension = ".jpeg";
        private const int ArtworkDecodeWidth = 400;

        public static string GetName(string key)
        {
            return Strings.ResourceManager.GetString(key + NameKeySuffix, Strings.Culture);
        }

        public static string GetDescription(string key)
        {
            return Strings.ResourceManager.GetString(key + DescriptionKeySuffix, Strings.Culture);
        }

        public static BitmapImage GetArtwork(string key)
        {
            BitmapImage artwork = new BitmapImage();
            artwork.BeginInit();
            artwork.UriSource = new Uri(ArtworkFolderUri + key + ArtworkExtension);
            artwork.DecodePixelWidth = ArtworkDecodeWidth;
            artwork.CacheOption = BitmapCacheOption.OnLoad;
            artwork.EndInit();
            artwork.Freeze();
            return artwork;
        }
    }
}
