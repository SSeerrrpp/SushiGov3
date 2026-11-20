using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public enum VerificationStatus
    {
        [EnumMember]
        Success = 0,

        [EnumMember]
        InvalidCode = 1,

        [EnumMember]
        CodeExpired = 2,

        [EnumMember]
        TooManyAttempts = 3
    }
}
