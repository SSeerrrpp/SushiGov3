using Microsoft.VisualStudio.TestTools.UnitTesting;
using SushiGo.Logic.Accounts;

namespace SushiGo.Server.Tests.Logic.Accounts
{
    [TestClass]
    public class ProfileValidatorTests
    {
        [TestMethod]
        [DataRow("#2A9D8F", true)]
        [DataRow("#2a9d8f", true)]
        [DataRow("2A9D8F", false)]
        [DataRow("#2A9D8", false)]
        [DataRow("#2A9D8F0", false)]
        [DataRow("#GGGGGG", false)]
        [DataRow(null, false)]
        public void IsValidFavoriteColor_GivenColor_ReturnsRuleResult(string favoriteColor, bool expectedResult)
        {
            bool isValid = ProfileValidator.IsValidFavoriteColor(favoriteColor);

            Assert.AreEqual(expectedResult, isValid);
        }

        [TestMethod]
        [DataRow((byte)1, true)]
        [DataRow((byte)25, true)]
        [DataRow((byte)0, false)]
        [DataRow((byte)26, false)]
        public void IsValidAvatarId_GivenAvatarId_ReturnsRuleResult(byte avatarId, bool expectedResult)
        {
            bool isValid = ProfileValidator.IsValidAvatarId(avatarId);

            Assert.AreEqual(expectedResult, isValid);
        }
    }
}
