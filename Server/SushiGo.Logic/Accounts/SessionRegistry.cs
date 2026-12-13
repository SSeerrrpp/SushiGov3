using System;
using System.Collections.Concurrent;
using System.Linq;

namespace SushiGo.Logic.Accounts
{
    public static class SessionRegistry
    {
        private static readonly ConcurrentDictionary<Guid, Player> sessions =
            new ConcurrentDictionary<Guid, Player>();

        public static Guid Register(Player player)
        {
            Guid sessionToken = Guid.NewGuid();
            sessions[sessionToken] = player;
            return sessionToken;
        }

        public static bool TryGetPlayer(Guid sessionToken, out Player player)
        {
            return sessions.TryGetValue(sessionToken, out player);
        }

        public static void Remove(Guid sessionToken)
        {
            sessions.TryRemove(sessionToken, out _);
        }

        public static bool IsOnline(int profileId)
        {
            return sessions.Values.Any(player => player.ProfileId == profileId);
        }

        public static bool IsUsernameInUse(string username)
        {
            return sessions.Values.Any(player => player.Username == username);
        }
    }
}