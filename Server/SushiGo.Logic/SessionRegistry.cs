using System;
using System.Collections.Concurrent;

namespace SushiGo.Logic
{
    public static class SessionRegistry
    {
        private static readonly ConcurrentDictionary<Guid, LoggedInPlayer> sessions =
            new ConcurrentDictionary<Guid, LoggedInPlayer>();

        public static Guid Register(LoggedInPlayer player)
        {
            Guid sessionToken = Guid.NewGuid();
            sessions[sessionToken] = player;
            return sessionToken;
        }

        public static bool TryGetPlayer(Guid sessionToken, out LoggedInPlayer player)
        {
            return sessions.TryGetValue(sessionToken, out player);
        }

        public static void Remove(Guid sessionToken)
        {
            sessions.TryRemove(sessionToken, out _);
        }
    }
}