using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class MatchSetup
    {
        [DataMember]
        public List<RoomPlayer> Players { get; set; }

        [DataMember]
        public int TotalRounds { get; set; }

        [DataMember]
        public int TurnTimeSeconds { get; set; }
    }
}
