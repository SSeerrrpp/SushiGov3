using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class MatchSettings
    {
        [DataMember]
        public int TotalRounds { get; set; }

        [DataMember]
        public int TurnTimeSeconds { get; set; }
    }
}
