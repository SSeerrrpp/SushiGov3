using System;
using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class LogInResult
    {
        [DataMember]
        public LogInStatus Status { get; set; }

        [DataMember]
        public Guid SessionToken { get; set; }

        [DataMember]
        public string Username { get; set; }

        [DataMember]
        public string FavoriteColor { get; set; }

        [DataMember]
        public byte AvatarId { get; set; }
    }
}
