using System;
using System.ServiceModel;

namespace SushiGo.Services.Contracts
{
    [ServiceContract(SessionMode = SessionMode.Required, CallbackContract = typeof(IRoomServiceCallback))]
    public interface IRoomService
    {
        [OperationContract(IsInitiating = true)]
        [FaultContract(typeof(ServiceFault))]
        CreateRoomResult CreateRoom(Guid sessionToken);

        [OperationContract(IsInitiating = true)]
        [FaultContract(typeof(ServiceFault))]
        JoinRoomStatus JoinRoom(Guid sessionToken, string roomCode);

        [OperationContract(IsOneWay = true, IsInitiating = false, IsTerminating = true)]
        void LeaveRoom();
    }
}