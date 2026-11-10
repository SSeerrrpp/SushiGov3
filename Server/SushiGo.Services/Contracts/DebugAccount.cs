using System;
using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class RegisteredAccount
    {
        [DataMember]
        public int AccountId { get; set; }

        [DataMember]
        public string Username { get; set; }

        [DataMember]
        public string Email { get; set; }

        [DataMember]
        public DateTime CreatedAt { get; set; }
    }
}
