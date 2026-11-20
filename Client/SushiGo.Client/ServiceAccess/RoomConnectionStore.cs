using System.ServiceModel;
using SushiGo.Client.SushiGoServer;

namespace SushiGo.Client.ServiceAccess
{
    public static class RoomConnectionStore
    {
        public static RoomServiceClient Client { get; private set; }

        public static RoomServiceCallback Callback { get; private set; }

        public static RoomServiceClient CreateClient()
        {
            Close();
            Callback = new RoomServiceCallback();
            Client = new RoomServiceClient(new InstanceContext(Callback));
            return Client;
        }

        public static void Close()
        {
            if (Client != null)
            {
                ServiceClientCloser.Close(Client);
                Client = null;
            }

            Callback = null;
        }
    }
}