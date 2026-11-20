using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class PlayerRoundScore
    {
        [DataMember]
        public string Username { get; set; }

        [DataMember]
        public int RoundPoints { get; set; }

        [DataMember]
        public int TotalPoints { get; set; }

        [DataMember]
        public int PuddingCount { get; set; }
    }
}
