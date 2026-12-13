namespace SushiGo.Logic.Accounts
{
    public class Player
    {
        public Player(int profileId, string username, string favoriteColor, byte avatarId)
        {
            ProfileId = profileId;
            Username = username;
            FavoriteColor = favoriteColor;
            AvatarId = avatarId;
        }

        public int ProfileId { get; }

        public string Username { get; }

        public string FavoriteColor { get; set; }

        public byte AvatarId { get; set; }

        public bool IsGuest => IsGuestProfileId(ProfileId);

        public static bool IsGuestProfileId(int profileId)
        {
            return profileId < 0;
        }
    }
}