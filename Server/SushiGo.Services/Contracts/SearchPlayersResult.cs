using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class SearchPlayersResult
    {
        [DataMember]
        public SearchPlayersStatus Status { get; set; }

        [DataMember]
        public List<FoundPlayer> Players { get; set; }
    }
}
