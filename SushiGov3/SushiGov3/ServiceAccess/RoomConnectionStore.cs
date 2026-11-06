using System.ServiceModel;
using SushiGov3.SushiGoServer;

namespace SushiGov3.ServiceAccess
{
    public static class RoomConnectionStore
    {
        public static RoomServiceClient Client { get; private set; }

        public static RoomServiceClient Open()
        {
            Close();
            Client = new RoomServiceClient(new InstanceContext(new RoomServiceCallback()));
            return Client;
        }

        public static void Close()
        {
            if (Client == null)
            {
                return;
            }

            ServiceClientCloser.Close(Client);
            Client = null;
        }
    }
}