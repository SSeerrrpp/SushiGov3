using System.Runtime.Serialization;

namespace SushiGo.Domain
{
    [DataContract]
    public enum LeaderboardCategory
    {
        [EnumMember]
        GamesWon = 0,

        [EnumMember]
        HighestScore = 1,

        [EnumMember]
        TotalPoints = 2,

        [EnumMember]
        GamesPlayed = 3
    }
}
