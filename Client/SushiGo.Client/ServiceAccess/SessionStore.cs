using System;
using SushiGo.Client.SushiGoServer;

namespace SushiGo.Client.ServiceAccess
{
    public static class SessionStore
    {
        public static Guid SessionToken { get; private set; }

        public static string Username { get; private set; }

        public static string FavoriteColor { get; private set; }

        public static byte AvatarId { get; private set; }

        public static bool IsGuest { get; private set; }

        public static void Start(LogInResult result, bool isGuest)
        {
            SessionToken = result.SessionToken;
            Username = result.Username;
            FavoriteColor = result.FavoriteColor;
            AvatarId = result.AvatarId;
            IsGuest = isGuest;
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
            IsGuest = false;
        }
    }
}
