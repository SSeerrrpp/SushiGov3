using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public enum SendFriendRequestStatus
    {
        [EnumMember]
        Sent = 0,

        [EnumMember]
        Accepted = 1,

        [EnumMember]
        AlreadySent = 2,

        [EnumMember]
        AlreadyFriends = 3,

        [EnumMember]
        PlayerNotFound = 4
    }
}
