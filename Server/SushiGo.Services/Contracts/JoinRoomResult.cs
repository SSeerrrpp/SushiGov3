using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class JoinRoomResult
    {
        [DataMember]
        public JoinRoomStatus Status { get; set; }

        [DataMember]
        public List<string> PlayerUsernames { get; set; }
    }
}
