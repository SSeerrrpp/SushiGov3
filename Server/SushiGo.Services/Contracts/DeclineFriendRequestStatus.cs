using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public enum DeclineFriendRequestStatus
    {
        [EnumMember]
        Declined = 0,

        [EnumMember]
        NoRequest = 1
    }
}
