using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public enum SearchPlayersStatus
    {
        [EnumMember]
        Success = 0,

        [EnumMember]
        InvalidQuery = 1
    }
}
