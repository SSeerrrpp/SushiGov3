using System.ServiceModel;

namespace SushiGo.Services.Contracts
{
    [ServiceContract]
    public interface IAccountService
    {
        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        LogInResult LogIn(string identifier, string password);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        RegistrationStatus Register(string username, string email, string password);
    }
}
