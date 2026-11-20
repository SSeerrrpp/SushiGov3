using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class RevealedCard
    {
        [DataMember]
        public string Username { get; set; }

        [DataMember]
        public string CardRoot { get; set; }
    }
}
