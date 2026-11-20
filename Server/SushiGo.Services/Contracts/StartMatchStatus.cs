using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public enum StartMatchStatus
    {
        [EnumMember]
        Success = 0,

        [EnumMember]
        NotHost = 1,

        [EnumMember]
        NotEnoughPlayers = 2,

        [EnumMember]
        InvalidSettings = 3,

        [EnumMember]
        MatchInProgress = 4
    }
}
