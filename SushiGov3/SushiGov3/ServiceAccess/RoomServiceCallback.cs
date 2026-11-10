using System;
using SushiGov3.SushiGoServer;

namespace SushiGov3.ServiceAccess
{
    public class RoomServiceCallback : IRoomServiceCallback
    {
        public event Action<string> PlayerJoined;

        public event Action<string> PlayerLeft;

        public event Action RoomClosed;

        public void NotifyPlayerJoined(string username)
        {
            PlayerJoined?.Invoke(username);
        }

        public void NotifyPlayerLeft(string username)
        {
            PlayerLeft?.Invoke(username);
        }

        public void NotifyRoomClosed()
        {
            RoomClosed?.Invoke();
        }
    }
}