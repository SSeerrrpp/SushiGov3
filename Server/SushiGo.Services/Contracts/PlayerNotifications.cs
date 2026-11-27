using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class PlayerNotifications
    {
        [DataMember]
        public List<ListedPlayer> FriendRequests { get; set; }

        [DataMember]
        public List<RoomInvitation> RoomInvitations { get; set; }
    }
}
