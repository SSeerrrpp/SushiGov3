using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class Friend
    {
        [DataMember]
        public string Username { get; set; }

        [DataMember]
        public string FavoriteColor { get; set; }

        [DataMember]
        public byte[] Avatar { get; set; }
    }
}
