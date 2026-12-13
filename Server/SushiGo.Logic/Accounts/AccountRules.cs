namespace SushiGo.Logic.Accounts
{
    public static class AccountRules
    {
        public const int MinUsernameLength = 3;
        public const int MaxUsernameLength = 30;
        public const string UsernamePattern = @"^[A-Za-z0-9_]+$";
        public const int MaxSearchResults = 6;

        public const int MinEmailLength = 1;
        public const int MaxEmailLength = 254;
        public const string EmailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        public const int MinPasswordLength = 8;
        public const int MaxPasswordLength = 64;
        public const string PasswordPattern = @"^(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).+$";

        public const int MaxFailedLogInAttempts = 5;
        public const int FailedLogInWindowMinutes = 15;
        public const int LogInLockMinutes = 15;

        public const int MaxRegistrationsPerIpAddress = 2;
        public const int RegistrationWindowHours = 24;


        public const string GuestUsernamePrefix = "Guest";
        public const int GuestNumberCount = 10000;
        public const string GuestNumberFormat = "D4";
        public const string GuestFavoriteColor = "#2A9D8F";
        public const byte GuestAvatarId = 1;

        public const int MaxGuestLogInsPerIpAddress = 10;
        public const int GuestLogInWindowMinutes = 60;
    }
}
