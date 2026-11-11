
using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class PlayerAccount
    {
        [DataMember]
        public string Email { get; set; }

        [DataMember]
        public string Username { get; set; }

        [DataMember]
        public string FavoriteColor { get; set; }

        [DataMember]
        public byte[] Avatar { get; set; }

        [DataMember]
        public ProfileStats Statistics { get; set; }
    }
}
