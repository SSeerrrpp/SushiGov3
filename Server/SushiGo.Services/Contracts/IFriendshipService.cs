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
        List<ListedPlayer> GetFriends(Guid sessionToken);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        List<ListedPlayer> GetFriendRequests(Guid sessionToken);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        List<ListedPlayer> SearchPlayers(Guid sessionToken, string username);
    }
}