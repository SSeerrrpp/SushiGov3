using System.Collections.Generic;
using System.ServiceModel;

namespace SushiGo.Services.Contracts
{
    [ServiceContract]
    public interface IDebugService
    {
        [OperationContract]
        List<DebugAccount> GetAccounts();

        [OperationContract]
        void DeleteAccount(int accountId);
    }
}
