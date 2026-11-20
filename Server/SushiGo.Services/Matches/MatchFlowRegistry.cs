using System.Collections.Concurrent;
using System.Linq;

namespace SushiGo.Services.Matches
{
    public static class MatchFlowRegistry
    {
        private static readonly ConcurrentDictionary<string, MatchFlow> flows =
            new ConcurrentDictionary<string, MatchFlow>();

        public static bool TryAdd(MatchFlow flow)
        {
            return flows.TryAdd(flow.RoomCode, flow);
        }

        public static void Remove(string roomCode)
        {
            flows.TryRemove(roomCode, out MatchFlow _);
        }

        public static bool TryFindByPlayer(int profileId, out MatchFlow flow)
        {
            flow = flows.Values.FirstOrDefault(candidate => candidate.HasPlayer(profileId));
            return flow != null;
        }
    }
}
