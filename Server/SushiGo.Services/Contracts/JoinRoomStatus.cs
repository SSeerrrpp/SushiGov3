using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public enum JoinRoomStatus
    {
        [EnumMember]
        Success = 0,

        [EnumMember]
        RoomNotFound = 1,

        [EnumMember]
        RoomFull = 2,

        [EnumMember]
        AlreadyInRoom = 3,

        [EnumMember]
        MatchInProgress = 4
    }
}