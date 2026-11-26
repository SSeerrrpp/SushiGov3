namespace SushiGo.DataAccess.Models
{
    public class AccountCredentials
    {
        public int AccountId { get; set; }

        public int ProfileId { get; set; }

        public string Username { get; set; }

        public string FavoriteColor { get; set; }

        public byte AvatarId { get; set; }

        public bool IsDeactivated { get; set; }

        public string PasswordHash { get; set; }

        public string Email { get; set; }

        public bool IsVerified { get; set; }
    }
}
