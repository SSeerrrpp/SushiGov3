using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class RoundResult
    {
        [DataMember]
        public int RoundNumber { get; set; }

        [DataMember]
        public List<PlayerRoundScore> Scores { get; set; }
    }
}
