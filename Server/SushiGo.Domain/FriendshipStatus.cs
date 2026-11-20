using System.Runtime.Serialization;

namespace SushiGo.Domain
{
    [DataContract]
    public enum FriendshipStatus : byte
    {
        [EnumMember]
        Pending = 0,

        [EnumMember]
        Accepted = 1,

        [EnumMember]
        Declined = 2
    }
}
