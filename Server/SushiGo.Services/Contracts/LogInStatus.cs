using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public enum LogInStatus
    {
        [EnumMember]
        Success = 0,

        [EnumMember]
        InvalidCredentials = 1,

        [EnumMember]
        AccountDeactivated = 2,

        [EnumMember]
        AccountNotVerified = 3,

        [EnumMember]
        TooManyAttempts = 4
    }
}
