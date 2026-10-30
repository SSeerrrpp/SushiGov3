using System.Text.RegularExpressions;

namespace SushiGo.Logic
{
    public static class RegistrationValidator
    {
        public static bool IsValidUsername(string username)
        {
            return IsWithinLength(username, RegistrationRules.MinUsernameLength, RegistrationRules.MaxUsernameLength)
                && Regex.IsMatch(username, RegistrationRules.UsernamePattern);
        }

        public static bool IsValidEmail(string email)
        {
            return IsWithinLength(email, 1, RegistrationRules.MaxEmailLength)
                && Regex.IsMatch(email, RegistrationRules.EmailPattern);
        }

        public static bool IsValidPassword(string password)
        {
            return IsWithinLength(password, RegistrationRules.MinPasswordLength, RegistrationRules.MaxPasswordLength)
                && Regex.IsMatch(password, RegistrationRules.PasswordPattern);
        }

        private static bool IsWithinLength(string value, int minLength, int maxLength)
        {
            return value != null
                && value.Length >= minLength
                && value.Length <= maxLength;
        }
    }
}
