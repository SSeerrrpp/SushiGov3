using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class PlayerProfile
    {
        [DataMember]
        public string Username { get; set; }

        [DataMember]
        public string FavoriteColor { get; set; }

        [DataMember]
        public byte AvatarId { get; set; }

        [DataMember]
        public ProfileStats Statistics { get; set; }

        [DataMember]
        public PlayerFriendshipStatus FriendshipStatus { get; set; }
    }
}
