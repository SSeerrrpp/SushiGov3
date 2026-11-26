using Microsoft.VisualStudio.TestTools.UnitTesting;
using SushiGo.Logic;
using SushiGo.Logic.Matches;

namespace SushiGo.Server.Tests.Logic.Matches
{
    [TestClass]
    public class MatchRegistryTests
    {
        private const string RoomCode = "TEST01";

        [TestCleanup]
        public void RemoveTestMatch()
        {
            MatchRegistry.Remove(RoomCode);
        }

        [TestMethod]
        public void TryAdd_NewRoomCode_ReturnsTrue()
        {
            Match match = TestMatches.CreateMatch(2, GameRules.MinRoundsPerMatch);

            bool isAdded = MatchRegistry.TryAdd(RoomCode, match);

            Assert.IsTrue(isAdded);
        }

        [TestMethod]
        public void TryAdd_RoomCodeInUse_ReturnsFalse()
        {
            MatchRegistry.TryAdd(RoomCode, TestMatches.CreateMatch(2, GameRules.MinRoundsPerMatch));
            Match secondMatch = TestMatches.CreateMatch(2, GameRules.MinRoundsPerMatch);

            bool isAdded = MatchRegistry.TryAdd(RoomCode, secondMatch);

            Assert.IsFalse(isAdded);
        }

        [TestMethod]
        public void TryGet_AddedRoomCode_ReturnsThatMatch()
        {
            Match match = TestMatches.CreateMatch(2, GameRules.MinRoundsPerMatch);
            MatchRegistry.TryAdd(RoomCode, match);

            MatchRegistry.TryGet(RoomCode, out Match foundMatch);

            Assert.AreSame(match, foundMatch);
        }

        [TestMethod]
        public void Remove_AddedRoomCode_LeavesNoMatchForThatCode()
        {
            MatchRegistry.TryAdd(RoomCode, TestMatches.CreateMatch(2, GameRules.MinRoundsPerMatch));

            MatchRegistry.Remove(RoomCode);

            Assert.IsFalse(MatchRegistry.TryGet(RoomCode, out Match _));
        }
    }
}
