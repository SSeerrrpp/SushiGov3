using System.ServiceModel;

namespace SushiGo.Services.Contracts
{
    public interface IRoomServiceCallback
    {
        [OperationContract(IsOneWay = true)]
        void NotifyPlayerJoined(string username);
    }
}