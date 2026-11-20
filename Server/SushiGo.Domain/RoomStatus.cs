using System.Runtime.Serialization;

namespace SushiGo.Domain
{
    [DataContract]
    public enum RoomStatus : byte
    {
        [EnumMember]
        Waiting = 0,

        [EnumMember]
        InProgress = 1,

        [EnumMember]
        Finished = 2,

        [EnumMember]
        Cancelled = 3
    }
}
