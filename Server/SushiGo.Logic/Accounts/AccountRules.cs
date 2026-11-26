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
    }
}
