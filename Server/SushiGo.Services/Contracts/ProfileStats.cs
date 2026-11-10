using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class ProfileStats
    {
        [DataMember]
        public int GamesPlayed { get; set; }

        [DataMember]
        public int GamesWon { get; set; }

        [DataMember]
        public int TotalPoints { get; set; }

        [DataMember]
        public int HighestScore { get; set; }
    }
}
