namespace SushiGo.DataAccess.Models
{
    public class LeaderboardRow
    {
        public int Position { get; set; }
        
        public string Username { get; set; }

        public byte AvatarId { get; set; }

        public int Value { get; set; }
    }
}
