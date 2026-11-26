using System.Collections.Generic;

namespace SushiGo.Logic.Matches
{
    public static class MatchRegistry
    {
        private static readonly Dictionary<string, Match> matches = new Dictionary<string, Match>();

        private static readonly object matchesLock = new object();

        public static bool TryAdd(string roomCode, Match match)
        {
            lock (matchesLock)
            {
                if (matches.ContainsKey(roomCode))
                {
                    return false;
                }

                matches.Add(roomCode, match);
                return true;
            }
        }

        public static bool TryGet(string roomCode, out Match match)
        {
            lock (matchesLock)
            {
                return matches.TryGetValue(roomCode, out match);
            }
        }

        public static void Remove(string roomCode)
        {
            lock (matchesLock)
            {
                matches.Remove(roomCode);
            }
        }
    }
}
