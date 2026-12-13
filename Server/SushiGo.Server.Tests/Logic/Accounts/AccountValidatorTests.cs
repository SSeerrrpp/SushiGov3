using Microsoft.VisualStudio.TestTools.UnitTesting;
using SushiGo.Logic.Accounts;

namespace SushiGo.Server.Tests.Logic.Accounts
{
    [TestClass]
    public class AccountValidatorTests
    {
        private const string EmailDomain = "@mail.com";

        [TestMethod]
        [DataRow("abc", true)]
        [DataRow("player_01", true)]
        [DataRow("abcdefghijklmnopqrstuvwxyz0123", true)]
        [DataRow("ab", false)]
        [DataRow("abcdefghijklmnopqrstuvwxyz01234", false)]
        [DataRow("bad name", false)]
        [DataRow("bad-name", false)]
        [DataRow(null, false)]
        public void IsValidUsername_GivenUsername_ReturnsRuleResult(string username, bool expectedResult)
        {
            bool isValid = AccountValidator.IsValidUsername(username);

            Assert.AreEqual(expectedResult, isValid);
        }

        [TestMethod]
        [DataRow("player@mail.com", true)]
        [DataRow("a@b.c", true)]
        [DataRow("playermail.com", false)]
        [DataRow("player@mail", false)]
        [DataRow("player one@mail.com", false)]
        [DataRow("", false)]
        [DataRow(null, false)]
        public void IsValidEmail_GivenEmail_ReturnsRuleResult(string email, bool expectedResult)
        {
            bool isValid = AccountValidator.IsValidEmail(email);

            Assert.AreEqual(expectedResult, isValid);
        }

        [TestMethod]
        public void IsValidEmail_LongerThanMaxLength_ReturnsFalse()
        {
            string email = new string('a', AccountRules.MaxEmailLength - EmailDomain.Length + 1) + EmailDomain;

            bool isValid = AccountValidator.IsValidEmail(email);

            Assert.IsFalse(isValid);
        }

        [TestMethod]
        [DataRow("Password1!", true)]
        [DataRow("Pass1!", false)]
        [DataRow("password1!", false)]
        [DataRow("Password!!", false)]
        [DataRow("Password12", false)]
        [DataRow(null, false)]
        public void IsValidPassword_GivenPassword_ReturnsRuleResult(string password, bool expectedResult)
        {
            bool isValid = AccountValidator.IsValidPassword(password);

            Assert.AreEqual(expectedResult, isValid);
        }

        [TestMethod]
        public void IsValidPassword_LongerThanMaxLength_ReturnsFalse()
        {
            string password = "P1!" + new string('a', AccountRules.MaxPasswordLength - 2);

            bool isValid = AccountValidator.IsValidPassword(password);

            Assert.IsFalse(isValid);
        }

        [TestMethod]
        [DataRow("Guest1234", true)]
        [DataRow("guestplayer", true)]
        [DataRow("MyGuest", false)]
        [DataRow(null, false)]
        public void IsGuestUsername_GivenUsername_ReturnsRuleResult(string username, bool expectedResult)
        {
            bool isGuest = AccountValidator.IsGuestUsername(username);

            Assert.AreEqual(expectedResult, isGuest);
        }
    }
}