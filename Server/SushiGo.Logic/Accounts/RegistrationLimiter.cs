using System;
using System.Collections.Generic;

namespace SushiGo.Logic.Accounts
{
    public class RegistrationLimiter
    {
        private readonly Dictionary<string, List<DateTime>> registrationTimes = new Dictionary<string, List<DateTime>>();
        private readonly object registrationTimesLock = new object();

        public bool TryRecordRegistration(string ipAddress, DateTime now)
        {
            lock (registrationTimesLock)
            {
                if (!registrationTimes.TryGetValue(ipAddress, out List<DateTime> times))
                {
                    times = new List<DateTime>();
                    registrationTimes[ipAddress] = times;
                }

                DateTime windowStart = now.AddHours(-AccountRules.RegistrationWindowHours);
                times.RemoveAll(time => time <= windowStart);

                if (times.Count >= AccountRules.MaxRegistrationsPerIpAddress)
                {
                    return false;
                }

                times.Add(now);
                return true;
            }
        }
    }
}
