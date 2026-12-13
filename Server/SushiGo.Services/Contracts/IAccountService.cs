using System;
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

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        PlayerAccount GetAccount(Guid sessionToken);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        void LogOut(Guid sessionToken);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        VerificationStatus VerifyAccount(string identifier, string code);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        ResendVerificationCodeStatus ResendVerificationCode(string identifier);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        LogInResult LogInAsGuest();
    }
}
