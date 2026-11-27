using System.ServiceModel;
using System.ServiceModel.Channels;

namespace SushiGo.Services
{
    public static class CallerAddress
    {
        private const string UnknownIpAddress = "unknown";

        public static string GetIpAddress()
        {
            MessageProperties properties = OperationContext.Current.IncomingMessageProperties;

            return properties.TryGetValue(RemoteEndpointMessageProperty.Name, out object property)
                ? ((RemoteEndpointMessageProperty)property).Address
                : UnknownIpAddress;
        }
    }
}
