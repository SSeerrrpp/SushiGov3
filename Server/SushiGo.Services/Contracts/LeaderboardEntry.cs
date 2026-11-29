using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class LeaderboardEntry
    {
        [DataMember]
        public int Position { get; set; }

        [DataMember]
        public string Username { get; set; }

        [DataMember]
        public byte AvatarId { get; set; }

        [DataMember]
        public int Value { get; set; }
    }
}
