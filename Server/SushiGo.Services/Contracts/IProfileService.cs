using System;
using System.ServiceModel;

namespace SushiGo.Services.Contracts
{
    [ServiceContract]
    public interface IProfileService
    {
        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        ProfileStats GetStatistics(Guid sessionToken);
    }
}
