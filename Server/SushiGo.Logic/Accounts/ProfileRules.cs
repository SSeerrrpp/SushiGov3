namespace SushiGo.Logic.Accounts
{
    public static class ProfileRules
    {
        public const string FavoriteColorPattern = @"^#[0-9A-Fa-f]{6}$";

        public const byte FirstAvatarId = 1;
        public const byte AvatarCount = 25;
    }
}
