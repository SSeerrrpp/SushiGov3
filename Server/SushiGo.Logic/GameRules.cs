namespace SushiGo.Logic
{
    public static class GameRules
    {
        public const int RoomCodeLength = 6;

        public const int RoomInvitationLifetimeSeconds = 60;

        public const int MinPlayersPerRoom = 2;

        public const int MaxPlayersPerRoom = 4;

        public const int DefaultPlayersPerRoom = 4;

        public const int MinRoundsPerMatch = 1;

        public const int MaxRoundsPerMatch = 3;

        public const int DefaultRoundsPerMatch = 3;

        public const int MinTurnTimeSeconds = 5;

        public const int MaxTurnTimeSeconds = 60;

        public const int DefaultTurnTimeSeconds = 15;

        public const int TwoPlayerHandSize = 10;

        public const int ThreePlayerHandSize = 9;

        public const int FourPlayerHandSize = 8;

        public const int LastCardDelaySeconds = 3;

        public const int MatchScreenWaitSeconds = 10;

        public const int ResultsScreenSeconds = 15;

        public const int LeaderboardSize = 10;
    }
}
