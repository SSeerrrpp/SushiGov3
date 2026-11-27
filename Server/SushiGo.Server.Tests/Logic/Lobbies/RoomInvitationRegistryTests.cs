using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SushiGo.Logic;
using SushiGo.Logic.Accounts;
using SushiGo.Logic.Lobbies;

namespace SushiGo.Server.Tests.Logic.Lobbies
{
    [TestClass]
    public class RoomInvitationRegistryTests
    {
        private const int SenderId = 9301;
        private const int ReceiverId = 9302;
        private const int OtherPlayerId = 9303;
        private const string RoomCode = "ABC234";

        private static readonly DateTime startTime = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
        private static readonly Player sender = new Player(SenderId, "sender", "#2A9D8F", 1);

        [TestMethod]
        public void TryAdd_NewInvitation_ReturnsTrue()
        {
            RoomInvitationRegistry registry = new RoomInvitationRegistry();

            bool isAdded = registry.TryAdd(sender, ReceiverId, RoomCode, startTime);

            Assert.IsTrue(isAdded);
        }

        [TestMethod]
        public void TryAdd_SameInvitationPending_ReturnsFalse()
        {
            RoomInvitationRegistry registry = CreateRegistryWithInvitation();

            bool isAdded = registry.TryAdd(sender, ReceiverId, RoomCode, startTime);

            Assert.IsFalse(isAdded);
        }

        [TestMethod]
        public void FindFor_Receiver_ReturnsInvitation()
        {
            RoomInvitationRegistry registry = CreateRegistryWithInvitation();

            int invitationCount = registry.FindFor(ReceiverId, startTime).Count;

            Assert.AreEqual(1, invitationCount);
        }

        [TestMethod]
        public void FindFor_OtherPlayer_ReturnsNoInvitations()
        {
            RoomInvitationRegistry registry = CreateRegistryWithInvitation();

            int invitationCount = registry.FindFor(OtherPlayerId, startTime).Count;

            Assert.AreEqual(0, invitationCount);
        }

        [TestMethod]
        public void FindFor_LifetimePassed_ReturnsNoInvitations()
        {
            RoomInvitationRegistry registry = CreateRegistryWithInvitation();
            DateTime afterLifetime = startTime.AddSeconds(GameRules.RoomInvitationLifetimeSeconds);

            int invitationCount = registry.FindFor(ReceiverId, afterLifetime).Count;

            Assert.AreEqual(0, invitationCount);
        }

        [TestMethod]
        public void GetSecondsLeft_HalfLifetimePassed_ReturnsHalfLifetime()
        {
            PendingRoomInvitation invitation = new PendingRoomInvitation(sender, ReceiverId, RoomCode, startTime);
            int halfLifetime = GameRules.RoomInvitationLifetimeSeconds / 2;

            int secondsLeft = invitation.GetSecondsLeft(startTime.AddSeconds(halfLifetime));

            Assert.AreEqual(GameRules.RoomInvitationLifetimeSeconds - halfLifetime, secondsLeft);
        }

        private static RoomInvitationRegistry CreateRegistryWithInvitation()
        {
            RoomInvitationRegistry registry = new RoomInvitationRegistry();
            registry.TryAdd(sender, ReceiverId, RoomCode, startTime);
            return registry;
        }
    }
}
