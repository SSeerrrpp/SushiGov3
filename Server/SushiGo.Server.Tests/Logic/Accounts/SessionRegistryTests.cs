using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SushiGo.Logic.Accounts;

namespace SushiGo.Server.Tests.Logic.Accounts
{
    [TestClass]
    public class SessionRegistryTests
    {
        private const int ProfileId = 9101;
        private const int OfflineProfileId = 9102;

        private Guid sessionToken;

        [TestCleanup]
        public void RemoveTestSession()
        {
            SessionRegistry.Remove(sessionToken);
        }

        [TestMethod]
        public void Register_NewPlayer_FindsPlayerByToken()
        {
            Player player = CreatePlayer();

            sessionToken = SessionRegistry.Register(player);

            SessionRegistry.TryGetPlayer(sessionToken, out Player foundPlayer);
            Assert.AreSame(player, foundPlayer);
        }

        [TestMethod]
        public void TryGetPlayer_UnknownToken_ReturnsFalse()
        {
            Guid unknownToken = Guid.NewGuid();

            bool isFound = SessionRegistry.TryGetPlayer(unknownToken, out Player _);

            Assert.IsFalse(isFound);
        }

        [TestMethod]
        public void Remove_RegisteredToken_ForgetsPlayer()
        {
            sessionToken = SessionRegistry.Register(CreatePlayer());

            SessionRegistry.Remove(sessionToken);

            Assert.IsFalse(SessionRegistry.TryGetPlayer(sessionToken, out Player _));
        }

        [TestMethod]
        public void IsOnline_RegisteredPlayer_ReturnsTrue()
        {
            sessionToken = SessionRegistry.Register(CreatePlayer());

            Assert.IsTrue(SessionRegistry.IsOnline(ProfileId));
        }

        [TestMethod]
        public void IsOnline_PlayerWithoutSession_ReturnsFalse()
        {
            Assert.IsFalse(SessionRegistry.IsOnline(OfflineProfileId));
        }

        [TestMethod]
        public void IsOnline_RemovedSession_ReturnsFalse()
        {
            sessionToken = SessionRegistry.Register(CreatePlayer());

            SessionRegistry.Remove(sessionToken);

            Assert.IsFalse(SessionRegistry.IsOnline(ProfileId));
        }

        private static Player CreatePlayer()
        {
            return new Player(ProfileId, "sessionPlayer", "#2A9D8F", 1);
        }
    }
}
