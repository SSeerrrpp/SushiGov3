using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public enum CreateRoomStatus
    {
        [EnumMember]
        Success = 0,

        [EnumMember]
        AlreadyInRoom = 1
    }
}