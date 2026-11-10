using System.Collections.Generic;
using System.ServiceModel;

namespace SushiGo.Services.Contracts
{
    [ServiceContract]
    public interface IAccountMaintenanceService
    {
        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        List<RegisteredAccount> GetRegisteredAccounts();

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        void DeleteAccount(int accountId);
    }
}