using System.ServiceModel;

namespace SushiGo.Services.Contracts
{
    public interface IRoomServiceCallback
    {
        [OperationContract(IsOneWay = true)]
        void NotifyPlayerJoined(string username);

        [OperationContract(IsOneWay = true)]
        void NotifyPlayerLeft(string username);

        [OperationContract(IsOneWay = true)]
        void NotifyRoomClosed();
    }
}