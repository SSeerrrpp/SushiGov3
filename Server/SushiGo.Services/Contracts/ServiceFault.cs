using System.Runtime.Serialization;

namespace SushiGo.Services.Contracts
{
    [DataContract]
    public class ServiceFault
    {
        [DataMember]
        public ServiceErrorCode ErrorCode { get; set; }
    }
}