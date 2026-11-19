using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public enum PlayerProfileStatus
    {
        [EnumMember]
        Success = 0,

        [EnumMember]
        PlayerNotFound = 1
    }
}
