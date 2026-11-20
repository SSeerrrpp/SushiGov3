using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class RoomPlayer
    {
        [DataMember]
        public string Username { get; set; }
        [DataMember]
        public string FavoriteColor { get; set; }
        [DataMember]
        public byte AvatarId { get; set; }
    }
}
