using System;
using System.Collections.Generic;

namespace SushiGo.Logic.Accounts
{
    public static class LogInAttemptRegistry
    {
        private static readonly Dictionary<(int AccountId, string IpAddress), FailedLogIns> failedLogIns =
            new Dictionary<(int AccountId, string IpAddress), FailedLogIns>();
        private static readonly object failedLogInsLock = new object();

        public static bool IsLocked(int accountId, string ipAddress, DateTime now)
        {
            lock (failedLogInsLock)
            {
                return failedLogIns.TryGetValue((accountId, ipAddress), out FailedLogIns failures)
                    && failures.LockedUntil.HasValue
                    && now < failures.LockedUntil.Value;
            }
        }

        public static void RecordFailure(int accountId, string ipAddress, DateTime now)
        {
            lock (failedLogInsLock)
            {
                if (!failedLogIns.TryGetValue((accountId, ipAddress), out FailedLogIns failures)
                    || IsExpired(failures, now))
                {
                    failures = new FailedLogIns { FirstFailureAt = now };
                    failedLogIns[(accountId, ipAddress)] = failures;
                }

                failures.Count++;

                if (failures.Count >= AccountRules.MaxFailedLogInAttempts)
                {
                    failures.LockedUntil = now.AddMinutes(AccountRules.LogInLockMinutes);
                }
            }
        }

        public static void RecordSuccess(int accountId, string ipAddress)
        {
            lock (failedLogInsLock)
            {
                failedLogIns.Remove((accountId, ipAddress));
            }
        }

        private static bool IsExpired(FailedLogIns failures, DateTime now)
        {
            return failures.LockedUntil.HasValue
                ? now >= failures.LockedUntil.Value
                : now >= failures.FirstFailureAt.AddMinutes(AccountRules.FailedLogInWindowMinutes);
        }

        private sealed class FailedLogIns
        {
            public DateTime FirstFailureAt { get; set; }

            public int Count { get; set; }

            public DateTime? LockedUntil { get; set; }
        }
    }
}
