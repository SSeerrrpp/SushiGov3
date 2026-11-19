using System.Text.RegularExpressions;

namespace SushiGo.Logic
{
    public static class ProfileValidator
    {
        public static bool IsValidFavoriteColor(string favoriteColor)
        {
            return favoriteColor != null
                && Regex.IsMatch(favoriteColor, ProfileRules.FavoriteColorPattern);
        }

        public static bool IsValidSearchQuery(string username)
        {
            return username != null
                && username.Length >= ProfileRules.MinSearchQueryLength
                && username.Length <= RegistrationRules.MaxUsernameLength
                && Regex.IsMatch(username, RegistrationRules.UsernamePattern);
        }

        public static bool IsValidAvatarId(byte avatarId)
        {
            return avatarId >= ProfileRules.FirstAvatarId
                && avatarId < ProfileRules.FirstAvatarId + ProfileRules.AvatarCount;
        }
    }
}
