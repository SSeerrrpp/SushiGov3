namespace SushiGo.Logic.Matches
{
    public class MatchOptions
    {
        public MatchOptions(int totalRounds, int turnTimeSeconds)
        {
            TotalRounds = totalRounds;
            TurnTimeSeconds = turnTimeSeconds;
        }

        public int TotalRounds { get; }

        public int TurnTimeSeconds { get; }

        public bool IsWithinRules => TotalRounds >= GameRules.MinRoundsPerMatch
            && TotalRounds <= GameRules.MaxRoundsPerMatch
            && TurnTimeSeconds >= GameRules.MinTurnTimeSeconds
            && TurnTimeSeconds <= GameRules.MaxTurnTimeSeconds;
    }
}
