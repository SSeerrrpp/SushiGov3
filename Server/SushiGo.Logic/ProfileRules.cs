namespace SushiGo.Logic
{
    public static class ProfileRules
    {
        public const string FavoriteColorPattern = @"^#[0-9A-Fa-f]{6}$";

        public const int MinSearchQueryLength = 3;

        public const int MaxSearchResults = 6;

        public const byte FirstAvatarId = 1;

        public const byte AvatarCount = 25;
    }
}
