using System;
using System.ServiceModel;
using SushiGo.Client.SushiGoServer;

namespace SushiGo.Client.ServiceAccess
{
    public static class RoomConnectionStore
    {
        public static RoomServiceClient Client { get; private set; }

        public static RoomServiceCallback Callback { get; private set; }

        public static event EventHandler ConnectionLost;

        public static RoomServiceClient CreateClient()
        {
            Close();
            Callback = new RoomServiceCallback();
            Client = new RoomServiceClient(new InstanceContext(Callback));
            Client.InnerChannel.Faulted += InnerChannel_Faulted;
            return Client;
        }

        public static void Leave()
        {
            if (Client == null)
            {
                return;
            }

            try
            {
                Client.LeaveRoom();
            }
            catch (Exception ex) when (ex is CommunicationException || ex is TimeoutException)
            {
                // TODO: Log that the server could not be told the player left (Phase A4).
            }
            finally
            {
                Close();
            }
        }

        public static void Close()
        {
            if (Client != null)
            {
                Client.InnerChannel.Faulted -= InnerChannel_Faulted;
                ServiceClientCloser.Close(Client);
                Client = null;
            }

            Callback = null;
        }

        private static void InnerChannel_Faulted(object sender, EventArgs e)
        {
            ConnectionLost?.Invoke(null, EventArgs.Empty);
        }
    }
}
