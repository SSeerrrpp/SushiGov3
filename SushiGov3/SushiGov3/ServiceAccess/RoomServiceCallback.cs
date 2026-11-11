using System;
using SushiGov3.SushiGoServer;

namespace SushiGov3.ServiceAccess
{
    public class RoomServiceCallback : IRoomServiceCallback
    {
        public event Action<RoomPlayer> PlayerJoined;

        public event Action<string> PlayerLeft;

        public event Action RoomClosed;

        public void NotifyPlayerJoined(RoomPlayer player)
        {
            PlayerJoined?.Invoke(player);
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