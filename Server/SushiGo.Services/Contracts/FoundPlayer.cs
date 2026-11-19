using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class FoundPlayer
    {
        [DataMember]
        public string Username { get; set; }

        [DataMember]
        public string FavoriteColor { get; set; }

        [DataMember]
        public bool IsFriend { get; set; }
    }
}
