using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public enum RegistrationStatus
    {
        [EnumMember]
        Success = 0,

        [EnumMember]
        InvalidUsername = 1,

        [EnumMember]
        InvalidEmail = 2,

        [EnumMember]
        InvalidPassword = 3,

        [EnumMember]
        UsernameTaken = 4,

        [EnumMember]
        EmailTaken = 5,

        [EnumMember]
        VerificationEmailFailed = 6,

        [EnumMember]
        TooManyRegistrations = 7
    }
}
