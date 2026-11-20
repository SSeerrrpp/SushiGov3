using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class MatchResult
    {
        [DataMember]
        public List<PlayerMatchResult> Players { get; set; }
    }
}
