using System;

namespace SushiGo.DataAccess
{
    public class RegisteredAccountSummary
    {
        public int AccountId { get; set; }

        public string Username { get; set; }

        public string Email { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
