using System;
using System.Collections.Generic;
using System.ServiceModel;

namespace SushiGo.Services.Contracts
{
    [ServiceContract]
    public interface IFriendshipService
    {
        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        List<Friend> GetFriends(Guid sessionToken);
    }
}