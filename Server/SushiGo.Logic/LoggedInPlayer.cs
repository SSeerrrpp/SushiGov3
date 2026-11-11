namespace SushiGo.Logic
{
    public class LoggedInPlayer
    {
        public LoggedInPlayer(int profileId, string username, string favoriteColor)
        {
            ProfileId = profileId;
            Username = username;
            FavoriteColor = favoriteColor;
        }

        public int ProfileId { get; set; }

        public string Username { get; set; }

        public string FavoriteColor { get; set; }
    }
}