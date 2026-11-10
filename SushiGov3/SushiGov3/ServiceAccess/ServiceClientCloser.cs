using System;
using System.ServiceModel;

namespace SushiGov3.ServiceAccess
{
    public static class ServiceClientCloser
    {
        public static void Close(ICommunicationObject client)
        {
            if (client.State == CommunicationState.Faulted)
            {
                client.Abort();
            }
            else
            {
                try
                {
                    client.Close();
                }
                catch (CommunicationException)
                {
                    client.Abort();
                }
                catch (TimeoutException)
                {
                    client.Abort();
                }
            }
        }
    }
}