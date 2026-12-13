using System;
using System.Text.RegularExpressions;

namespace SushiGo.Logic.Accounts
{
    public static class AccountValidator
    {
        public static bool IsValidUsername(string username)
        {
            return IsWithinLength(username, AccountRules.MinUsernameLength, AccountRules.MaxUsernameLength)
                && Regex.IsMatch(username, AccountRules.UsernamePattern);
        }

        public static bool IsValidEmail(string email)
        {
            return IsWithinLength(email, AccountRules.MinEmailLength, AccountRules.MaxEmailLength)
                && Regex.IsMatch(email, AccountRules.EmailPattern);
        }

        public static bool IsValidPassword(string password)
        {
            return IsWithinLength(password, AccountRules.MinPasswordLength, AccountRules.MaxPasswordLength)
                && Regex.IsMatch(password, AccountRules.PasswordPattern);
        }

        public static bool IsGuestUsername(string username)
        {
            return username != null
                && username.StartsWith(AccountRules.GuestUsernamePrefix, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsWithinLength(string value, int minLength, int maxLength)
        {
            return value != null
                && value.Length >= minLength
                && value.Length <= maxLength;
        }
    }
}
