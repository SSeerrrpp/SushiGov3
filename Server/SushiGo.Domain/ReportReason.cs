using System.Runtime.Serialization;

namespace SushiGo.Domain
{
    [DataContract]
    public enum ReportReason : byte
    {
        [EnumMember]
        OffensiveUsername = 0,

        [EnumMember]
        OffensiveChat = 1,

        [EnumMember]
        Cheating = 2,

        [EnumMember]
        AbandoningMatches = 3
    }
}
