using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class PlayerMatchResult
    {
        [DataMember]
        public string Username { get; set; }

        [DataMember]
        public int Placement { get; set; }

        [DataMember]
        public int TotalPoints { get; set; }

        [DataMember]
        public List<int> RoundPoints { get; set; }

        [DataMember]
        public int PuddingPoints { get; set; }

        [DataMember]
        public int PuddingCount { get; set; }

        [DataMember]
        public bool IsWinner { get; set; }
    }
}
