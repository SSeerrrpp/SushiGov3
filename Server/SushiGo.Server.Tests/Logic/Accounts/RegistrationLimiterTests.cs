using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SushiGo.Logic.Accounts;

namespace SushiGo.Server.Tests.Logic.Accounts
{
    [TestClass]
    public class RegistrationLimiterTests
    {
        private const string IpAddress = "10.0.0.1";
        private const string OtherIpAddress = "10.0.0.2";

        private static readonly DateTime startTime = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

        private static readonly TimeSpan registrationWindow =
            TimeSpan.FromHours(AccountRules.RegistrationWindowHours);

        [TestMethod]
        public void TryRecordRegistration_BelowLimit_ReturnsTrue()
        {
            RegistrationLimiter limiter =
                CreateLimiterWithRegistrations(AccountRules.MaxRegistrationsPerIpAddress - 1);

            bool isRecorded = limiter.TryRecordRegistration(IpAddress, startTime);

            Assert.IsTrue(isRecorded);
        }

        [TestMethod]
        public void TryRecordRegistration_LimitReached_ReturnsFalse()
        {
            RegistrationLimiter limiter = CreateLimiterWithRegistrations(AccountRules.MaxRegistrationsPerIpAddress);

            bool isRecorded = limiter.TryRecordRegistration(IpAddress, startTime);

            Assert.IsFalse(isRecorded);
        }

        [TestMethod]
        public void TryRecordRegistration_WindowPassed_ReturnsTrue()
        {
            RegistrationLimiter limiter = CreateLimiterWithRegistrations(AccountRules.MaxRegistrationsPerIpAddress);
            DateTime afterWindow = startTime.AddHours(AccountRules.RegistrationWindowHours);

            bool isRecorded = limiter.TryRecordRegistration(IpAddress, afterWindow);

            Assert.IsTrue(isRecorded);
        }

        [TestMethod]
        public void TryRecordRegistration_LimitReachedOnOtherIpAddress_ReturnsTrue()
        {
            RegistrationLimiter limiter = CreateLimiterWithRegistrations(AccountRules.MaxRegistrationsPerIpAddress);

            bool isRecorded = limiter.TryRecordRegistration(OtherIpAddress, startTime);

            Assert.IsTrue(isRecorded);
        }

        [TestMethod]
        public void TryRecordRegistration_GuestLimitReached_ReturnsFalse()
        {
            RegistrationLimiter limiter = new RegistrationLimiter(
                AccountRules.MaxGuestLogInsPerIpAddress,
                TimeSpan.FromMinutes(AccountRules.GuestLogInWindowMinutes));
            RecordRegistrations(limiter, AccountRules.MaxGuestLogInsPerIpAddress);

            bool isRecorded = limiter.TryRecordRegistration(IpAddress, startTime);

            Assert.IsFalse(isRecorded);
        }

        private static RegistrationLimiter CreateLimiterWithRegistrations(int count)
        {
            RegistrationLimiter limiter = new RegistrationLimiter(
                AccountRules.MaxRegistrationsPerIpAddress,
                registrationWindow);
            RecordRegistrations(limiter, count);

            return limiter;
        }

        private static void RecordRegistrations(RegistrationLimiter limiter, int count)
        {
            for (int registration = 0; registration < count; registration++)
            {
                limiter.TryRecordRegistration(IpAddress, startTime);
            }
        }
    }
}
