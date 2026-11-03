using System;
using System.ServiceModel;

namespace SushiGo.Services.Contracts
{
    [ServiceContract]
    public interface IRoomService
    {
        [OperationContract]
        RoomCreationResult CreateRoom(Guid sessionToken);
    }
}
