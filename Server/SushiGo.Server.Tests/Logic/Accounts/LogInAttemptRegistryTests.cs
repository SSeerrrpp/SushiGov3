using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SushiGo.Logic.Accounts;

namespace SushiGo.Server.Tests.Logic.Accounts
{
    [TestClass]
    public class LogInAttemptRegistryTests
    {
        private const int AccountId = 9201;
        private const string OwnerIpAddress = "10.0.0.1";
        private const string AttackerIpAddress = "10.0.0.2";

        private static readonly DateTime startTime = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

        [TestCleanup]
        public void ClearTestAccount()
        {
            LogInAttemptRegistry.RecordSuccess(AccountId, OwnerIpAddress);
            LogInAttemptRegistry.RecordSuccess(AccountId, AttackerIpAddress);
        }

        [TestMethod]
        public void IsLocked_FewerFailuresThanMax_ReturnsFalse()
        {
            RecordFailures(AccountRules.MaxFailedLogInAttempts - 1, OwnerIpAddress, startTime);

            bool isLocked = LogInAttemptRegistry.IsLocked(AccountId, OwnerIpAddress, startTime);

            Assert.IsFalse(isLocked);
        }

        [TestMethod]
        public void IsLocked_MaxFailures_ReturnsTrue()
        {
            RecordFailures(AccountRules.MaxFailedLogInAttempts, OwnerIpAddress, startTime);

            bool isLocked = LogInAttemptRegistry.IsLocked(AccountId, OwnerIpAddress, startTime);

            Assert.IsTrue(isLocked);
        }

        [TestMethod]
        public void IsLocked_LockTimePassed_ReturnsFalse()
        {
            RecordFailures(AccountRules.MaxFailedLogInAttempts, OwnerIpAddress, startTime);
            DateTime afterLock = startTime.AddMinutes(AccountRules.LogInLockMinutes);

            bool isLocked = LogInAttemptRegistry.IsLocked(AccountId, OwnerIpAddress, afterLock);

            Assert.IsFalse(isLocked);
        }

        [TestMethod]
        public void RecordFailure_AfterWindowPassed_StartsNewCount()
        {
            RecordFailures(AccountRules.MaxFailedLogInAttempts - 1, OwnerIpAddress, startTime);
            DateTime afterWindow = startTime.AddMinutes(AccountRules.FailedLogInWindowMinutes);

            LogInAttemptRegistry.RecordFailure(AccountId, OwnerIpAddress, afterWindow);

            Assert.IsFalse(LogInAttemptRegistry.IsLocked(AccountId, OwnerIpAddress, afterWindow));
        }

        [TestMethod]
        public void RecordSuccess_AfterFailures_ClearsCount()
        {
            RecordFailures(AccountRules.MaxFailedLogInAttempts - 1, OwnerIpAddress, startTime);

            LogInAttemptRegistry.RecordSuccess(AccountId, OwnerIpAddress);

            LogInAttemptRegistry.RecordFailure(AccountId, OwnerIpAddress, startTime);
            Assert.IsFalse(LogInAttemptRegistry.IsLocked(AccountId, OwnerIpAddress, startTime));
        }

        [TestMethod]
        public void IsLocked_LockedFromOtherIpAddress_ReturnsFalse()
        {
            RecordFailures(AccountRules.MaxFailedLogInAttempts, AttackerIpAddress, startTime);

            bool isLocked = LogInAttemptRegistry.IsLocked(AccountId, OwnerIpAddress, startTime);

            Assert.IsFalse(isLocked);
        }

        private static void RecordFailures(int count, string ipAddress, DateTime now)
        {
            for (int failure = 0; failure < count; failure++)
            {
                LogInAttemptRegistry.RecordFailure(AccountId, ipAddress, now);
            }
        }
    }
}
