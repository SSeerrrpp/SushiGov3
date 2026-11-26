using Microsoft.VisualStudio.TestTools.UnitTesting;
using SushiGo.Logic.Matches;

namespace SushiGo.Server.Tests.Logic.Matches
{
    [TestClass]
    public class MatchOptionsTests
    {
        [TestMethod]
        [DataRow(1, 15, true)]
        [DataRow(3, 15, true)]
        [DataRow(3, 5, true)]
        [DataRow(3, 60, true)]
        [DataRow(0, 15, false)]
        [DataRow(4, 15, false)]
        [DataRow(3, 4, false)]
        [DataRow(3, 61, false)]
        public void IsWithinRules_RoundsAndTurnTime_ReturnsRuleResult(
            int totalRounds,
            int turnTimeSeconds,
            bool expectedResult)
        {
            MatchOptions options = new MatchOptions(totalRounds, turnTimeSeconds);

            bool isWithinRules = options.IsWithinRules;

            Assert.AreEqual(expectedResult, isWithinRules);
        }
    }
}
