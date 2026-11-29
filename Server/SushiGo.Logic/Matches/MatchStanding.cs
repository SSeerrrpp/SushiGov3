using System.Collections.Generic;

namespace SushiGo.Logic.Matches
{
    public class MatchStanding
    {
        public int ProfileId { get; internal set; }

        public string Username { get; internal set; }

        public IReadOnlyList<int> RoundPoints { get; internal set; }

        public int PuddingCount { get; internal set; }

        public int PuddingPoints { get; internal set; }

        public int TotalPoints { get; internal set; }

        public int Placement { get; internal set; }

        public bool IsWinner { get; internal set; }
    }
}
