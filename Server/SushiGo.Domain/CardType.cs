using System.Runtime.Serialization;

namespace SushiGo.Domain
{
    [DataContract]
    public enum CardType : byte
    {
        [EnumMember]
        Nigiri = 1,

        [EnumMember]
        Wasabi = 2,

        [EnumMember]
        Tempura = 3,

        [EnumMember]
        Sashimi = 4,

        [EnumMember]
        Dumpling = 5,

        [EnumMember]
        MakiRoll = 6,

        [EnumMember]
        Pudding = 7
    }
}
