namespace SushiGo.Logic.Accounts
{
    public static class VerificationRules
    {
        public const int CodeLength = 6;
        public const int CodeLifetimeMinutes = 15;
        public const int MaxFailedAttempts = 5;
        public const int ResendCooldownSeconds = 60;
        public const int UnverifiedAccountLifetimeHours = 24;
    }
}
