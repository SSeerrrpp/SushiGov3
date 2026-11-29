using Microsoft.VisualStudio.TestTools.UnitTesting;
using SushiGo.Logic.Chat;

namespace SushiGo.Server.Tests.Logic.Chat
{
    [TestClass]
    public class ChatValidatorTests
    {
        [TestMethod]
        [DataRow("hola", true)]
        [DataRow("", false)]
        [DataRow("  ", false)]
        [DataRow("firstline\nsecondline", false)]
        [DataRow("tab\tthere", false)]
        [DataRow(null, false)]
        public void IsValidMessage_GivenMessage_ReturnsRuleResult(string message, bool expectedResult)
        {
            bool isValid = ChatValidator.IsValidMessage(message);

            Assert.AreEqual(expectedResult, isValid);
        }

        [TestMethod]
        public void IsValidMessage_MaxLengthMessage_ReturnsTrue()
        {
            string message = new string('a', ChatRules.MaxMessageLength);

            Assert.IsTrue(ChatValidator.IsValidMessage(message));
        }

        [TestMethod]
        public void IsValidMessage_TooLongMessage_ReturnsFalse()
        {
            string message = new string('a', ChatRules.MaxMessageLength + 1);

            Assert.IsFalse(ChatValidator.IsValidMessage(message));
        }
    }
}
