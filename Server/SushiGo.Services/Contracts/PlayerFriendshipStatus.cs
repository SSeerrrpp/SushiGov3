using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public enum PlayerFriendshipStatus
    {
        [EnumMember]
        None = 0,

        [EnumMember]
        RequestSent = 1,

        [EnumMember]
        RequestReceived = 2,

        [EnumMember]
        Friends = 3
    }
}
