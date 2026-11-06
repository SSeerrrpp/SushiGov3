using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class CreateRoomResult
    {
        [DataMember]
        public CreateRoomStatus Status { get; set; }

        [DataMember]
        public string RoomCode { get; set; }
    }
}