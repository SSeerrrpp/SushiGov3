using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public enum UpdateFavoriteColorStatus
    {
        [EnumMember]
        Success = 0,

        [EnumMember]
        InvalidColor = 1
    }
}
