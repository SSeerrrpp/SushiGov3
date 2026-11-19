namespace SushiGo.Logic
{
    public class LoggedInPlayer
    {
        public LoggedInPlayer(int profileId, string username, string favoriteColor, byte avatarId)
        {
            ProfileId = profileId;
            Username = username;
            FavoriteColor = favoriteColor;
            AvatarId = avatarId;
        }

        public int ProfileId { get; set; }

        public string Username { get; set; }

        public string FavoriteColor { get; set; }

        public byte AvatarId { get; set; }
    }
}