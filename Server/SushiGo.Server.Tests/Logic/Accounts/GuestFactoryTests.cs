using System;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SushiGo.Logic.Accounts;

namespace SushiGo.Server.Tests.Logic.Accounts
{
    [TestClass]
    public class GuestFactoryTests
    {
        private const int TakenProfileId = 9201;

        private const string GuestUsernamePattern = @"^Guest\d{4}$";

        private Guid sessionToken;

        [TestCleanup]
        public void RemoveTestSession()
        {
            SessionRegistry.Remove(sessionToken);
        }

        [TestMethod]
        public void CreateGuest_NewGuest_IsGuest()
        {
            Player guest = GuestFactory.CreateGuest();

            Assert.IsTrue(guest.IsGuest);
        }

        [TestMethod]
        public void CreateGuest_NewGuest_HasGuestUsername()
        {
            Player guest = GuestFactory.CreateGuest();

            StringAssert.Matches(guest.Username, new Regex(GuestUsernamePattern));
        }

        [TestMethod]
        public void CreateGuest_TwoGuests_HaveDifferentUsernames()
        {
            Player firstGuest = GuestFactory.CreateGuest();

            Player secondGuest = GuestFactory.CreateGuest();

            Assert.AreNotEqual(firstGuest.Username, secondGuest.Username);
        }

        [TestMethod]
        public void CreateGuest_NextUsernameInUse_SkipsIt()
        {
            Player previousGuest = GuestFactory.CreateGuest();
            string takenUsername = GuestFactory.ToGuestUsername(previousGuest.ProfileId - 1);
            sessionToken = SessionRegistry.Register(new Player(TakenProfileId, takenUsername, "#2A9D8F", 1));

            Player guest = GuestFactory.CreateGuest();

            Assert.AreNotEqual(takenUsername, guest.Username);
        }

        [TestMethod]
        [DataRow(-1, "Guest0001")]
        [DataRow(-42, "Guest0042")]
        [DataRow(-10001, "Guest0001")]
        public void ToGuestUsername_GivenGuestId_ReturnsFourDigitName(int guestId, string expectedUsername)
        {
            string username = GuestFactory.ToGuestUsername(guestId);

            Assert.AreEqual(expectedUsername, username);
        }
    }
}