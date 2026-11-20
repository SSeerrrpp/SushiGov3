using System;
using SushiGo.Client.SushiGoServer;

namespace SushiGo.Client.ServiceAccess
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