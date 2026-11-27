using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public enum InviteToRoomStatus
    {
        [EnumMember]
        Sent = 0,

        [EnumMember]
        NotInRoom = 1,

        [EnumMember]
        PlayerNotFound = 2,

        [EnumMember]
        NotFriends = 3,

        [EnumMember]
        AlreadyInvited = 4,

        [EnumMember]
        AlreadyInRoom = 5,

        [EnumMember]
        RoomUnavailable = 6
    }
}
