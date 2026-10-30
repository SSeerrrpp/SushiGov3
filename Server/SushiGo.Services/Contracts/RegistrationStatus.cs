using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public enum RegistrationStatus
    {
        [EnumMember]
        Success = 0,

        [EnumMember]
        InvalidData = 1,
        [EnumMember]
        InvalidUsername = 2,
        [EnumMember]
        InvalidEmail = 3,
        [EnumMember]
        InvalidPassword = 4,

        [EnumMember]
        UsernameTaken = 5,

        [EnumMember]
        EmailTaken = 6
    }
}
