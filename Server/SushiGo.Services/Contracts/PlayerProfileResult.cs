using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class PlayerProfileResult
    {
        [DataMember]
        public PlayerProfileStatus Status { get; set; }

        [DataMember]
        public PlayerProfile Profile { get; set; }
    }
}
