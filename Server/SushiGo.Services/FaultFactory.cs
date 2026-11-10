using System.ServiceModel;
using SushiGo.Services.Contracts;

namespace SushiGo.Services
{
    public static class FaultFactory
    {
        public static FaultException<ServiceFault> Create(ServiceErrorCode errorCode)
        {
            ServiceFault fault = new ServiceFault { ErrorCode = errorCode };

            return new FaultException<ServiceFault>(fault, new FaultReason(errorCode.ToString()));
        }
    }
}