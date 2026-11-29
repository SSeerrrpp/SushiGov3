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
        JoinRoomResult JoinRoom(Guid sessionToken, string roomCode);

        [OperationContract(IsOneWay = true, IsInitiating = false, IsTerminating = true)]
        void LeaveRoom();

        [OperationContract(IsInitiating = false)]
        [FaultContract(typeof(ServiceFault))]
        StartMatchStatus StartMatch(MatchSettings settings);

        [OperationContract(IsInitiating = false)]
        [FaultContract(typeof(ServiceFault))]
        InviteToRoomStatus InviteToRoom(string username);

        [OperationContract(IsOneWay = true, IsInitiating = false)]
        void ReportMatchScreenReady();

        [OperationContract(IsOneWay = true, IsInitiating = false)]
        void SelectCard(string cardKey);

        [OperationContract(IsOneWay = true, IsInitiating = false)]
        void ClearSelection();

        [OperationContract(IsOneWay = true, IsInitiating = false)]
        void SendChatMessage(string message);
    }
}
