using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public enum UpdateAvatarStatus
    {
        [EnumMember]
        Success = 0,

        [EnumMember]
        InvalidAvatar = 1
    }
}
