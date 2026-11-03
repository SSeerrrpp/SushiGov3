using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class RoomCreationResult
    {
        //[DataMember]
        //public RoomCreationStatus Status { get; set; }
        [DataMember]
        public string RoomCode { get; set; }
        [DataMember]
        public string HostProfileId { get; set; }
    }
}
