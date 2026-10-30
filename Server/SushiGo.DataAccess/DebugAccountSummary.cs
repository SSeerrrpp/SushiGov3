using System;

namespace SushiGo.DataAccess
{
    public class DebugAccountSummary
    {
        public int AccountId { get; set; }

        public string Username { get; set; }

        public string Email { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
