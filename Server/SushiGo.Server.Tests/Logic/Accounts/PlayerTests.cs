using Microsoft.VisualStudio.TestTools.UnitTesting;
using SushiGo.Logic.Accounts;

namespace SushiGo.Server.Tests.Logic.Accounts
{
    [TestClass]
    public class PlayerTests
    {
        [TestMethod]
        [DataRow(-1, true)]
        [DataRow(1, false)]
        public void IsGuestProfileId_GivenProfileId_ReturnsRuleResult(int profileId, bool expectedResult)
        {
            bool isGuest = Player.IsGuestProfileId(profileId);

            Assert.AreEqual(expectedResult, isGuest);
        }
    }
}