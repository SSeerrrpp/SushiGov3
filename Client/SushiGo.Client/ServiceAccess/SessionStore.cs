using System;

namespace SushiGo.Client.ServiceAccess
{
    public static class SessionStore
    {
        public static Guid SessionToken { get; private set; }

        public static string Username { get; private set; }

        public static string FavoriteColor { get; private set; }

        public static byte AvatarId { get; private set; }

        public static void Start(Guid sessionToken, string username, string favoriteColor, byte avatarId)
        {
            SessionToken = sessionToken;
            Username = username;
            FavoriteColor = favoriteColor;
            AvatarId = avatarId;
        }

        public static void UpdateFavoriteColor(string favoriteColor)
        {
            FavoriteColor = favoriteColor;
        }

        public static void UpdateAvatarId(byte avatarId)
        {
            AvatarId = avatarId;
        }

        public static void Clear()
        {
            SessionToken = Guid.Empty;
            Username = null;
            FavoriteColor = null;
            AvatarId = 0;
        }
    }
}
