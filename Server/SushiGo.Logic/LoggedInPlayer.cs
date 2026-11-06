namespace SushiGo.Logic
{
    public class LoggedInPlayer
    {
        public LoggedInPlayer(int profileId, string username)
        {
            ProfileId = profileId;
            Username = username;
        }

        public int ProfileId { get; set; }

        public string Username { get; set; }
    }
}
