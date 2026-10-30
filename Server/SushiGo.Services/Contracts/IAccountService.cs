using System.ServiceModel;

namespace SushiGo.Services.Contracts
{
    [ServiceContract]
    public interface IAccountService
    {
        [OperationContract]
        LogInResult LogIn(string identifier, string password);

        [OperationContract]
        RegistrationStatus AttemptRegistration(string username, string email, string password);

    }
}
