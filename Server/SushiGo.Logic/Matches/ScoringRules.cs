using System.Collections.Generic;

namespace SushiGo.Logic.Matches
{
    public static class ScoringRules
    {
        public const int WasabiMultiplier = 3;

        public const int TempuraSetSize = 2;

        public const int TempuraSetPoints = 5;

        public const int SashimiSetSize = 3;

        public const int SashimiSetPoints = 10;

        public const int MakiMostRollsPoints = 6;

        public const int MakiSecondMostRollsPoints = 3;

        public const int PuddingMostPoints = 6;

        public const int PuddingFewestPenalty = 6;

        public const int MinPlayersForPuddingPenalty = 3;

        public static readonly IReadOnlyList<int> DumplingPointsByCount = new[] { 0, 1, 3, 6, 10, 15 };
    }
}
