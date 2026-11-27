using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class RoomInvitation
    {
        [DataMember]
        public string Username { get; set; }

        [DataMember]
        public string FavoriteColor { get; set; }

        [DataMember]
        public byte AvatarId { get; set; }

        [DataMember]
        public string RoomCode { get; set; }

        [DataMember]
        public int SecondsLeft { get; set; }
    }
}
