using System;
using System.Globalization;
using System.Windows.Media.Imaging;

namespace SushiGo.Client.Views.Shared
{
    public static class AvatarResources
    {
        private const byte FirstAvatarId = 1;

        private const byte AvatarCount = 25;

        private const string AvatarFolderUri =
            "pack://application:,,,/SushiGo.Client;component/Resources/Images/Avatars/";

        private const string AvatarFilePrefix = "Avatar";

        private const string AvatarNumberFormat = "D2";

        private const string AvatarExtension = ".png";

        public static BitmapImage GetAvatar(byte avatarId)
        {
            byte shownAvatarId = IsKnownAvatarId(avatarId) ? avatarId : FirstAvatarId;
            string fileName = AvatarFilePrefix
                + shownAvatarId.ToString(AvatarNumberFormat, CultureInfo.InvariantCulture)
                + AvatarExtension;

            BitmapImage avatar = new BitmapImage();
            avatar.BeginInit();
            avatar.UriSource = new Uri(AvatarFolderUri + fileName);
            avatar.CacheOption = BitmapCacheOption.OnLoad;
            avatar.EndInit();
            avatar.Freeze();
            return avatar;
        }

        private static bool IsKnownAvatarId(byte avatarId)
        {
            return avatarId >= FirstAvatarId && avatarId < FirstAvatarId + AvatarCount;
        }
    }
}
