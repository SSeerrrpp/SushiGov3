using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public enum ServiceErrorCode
    {
        [EnumMember]
        DatabaseUnavailable = 0,

        [EnumMember]
        SessionExpired = 1,

        [EnumMember]
        Unexpected = 2,

        [EnumMember]
        GuestNotAllowed = 3
    }
}