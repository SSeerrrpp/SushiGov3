using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public enum ResendVerificationCodeStatus
    {
        [EnumMember]
        Sent = 0,

        [EnumMember]
        TooSoon = 1,

        [EnumMember]
        EmailFailed = 2
    }
}
