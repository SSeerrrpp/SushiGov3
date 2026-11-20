using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class TurnState
    {
        [DataMember]
        public int RoundNumber { get; set; }

        [DataMember]
        public int TurnNumber { get; set; }

        [DataMember]
        public List<string> Hand { get; set; }

        [DataMember]
        public int SecondsLeft { get; set; }

        [DataMember]
        public bool IsLastCard { get; set; }
    }
}
