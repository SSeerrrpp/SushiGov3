using System;
using System.Collections.Generic;

namespace SushiGo.Logic.Accounts
{
    public class RegistrationLimiter
    {
        private readonly Dictionary<string, List<DateTime>> registrationTimes =
            new Dictionary<string, List<DateTime>>();
        private readonly object registrationTimesLock = new object();
        private readonly int maxRegistrations;
        private readonly TimeSpan window;

        public RegistrationLimiter(int maxRegistrations, TimeSpan window)
        {
            this.maxRegistrations = maxRegistrations;
            this.window = window;
        }

        public bool TryRecordRegistration(string ipAddress, DateTime now)
        {
            lock (registrationTimesLock)
            {
                if (!registrationTimes.TryGetValue(ipAddress, out List<DateTime> times))
                {
                    times = new List<DateTime>();
                    registrationTimes[ipAddress] = times;
                }

                DateTime windowStart = now - window;
                times.RemoveAll(time => time <= windowStart);

                if (times.Count >= maxRegistrations)
                {
                    return false;
                }

                times.Add(now);
                return true;
            }
        }
    }
}
