namespace SushiGo.Services.Matches
{
    public enum MatchPhase
    {
        WaitingForScreens = 0,

        PlayingTurn = 1,

        LastCardPause = 2,

        Finished = 3
    }
}
