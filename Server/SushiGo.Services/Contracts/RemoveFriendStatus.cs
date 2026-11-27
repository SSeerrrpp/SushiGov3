using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public enum RemoveFriendStatus
    {
        [EnumMember]
        Removed = 0,

        [EnumMember]
        NotFriends = 1
    }
}
