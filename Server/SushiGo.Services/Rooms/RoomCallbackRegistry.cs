using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ServiceModel;
using SushiGo.Logic.Accounts;
using SushiGo.Services.Contracts;

namespace SushiGo.Services.Rooms
{
    public static class RoomCallbackRegistry
    {
        private static readonly ConcurrentDictionary<int, IRoomServiceCallback> callbacks =
            new ConcurrentDictionary<int, IRoomServiceCallback>();

        public static void Register(int profileId, IRoomServiceCallback callback)
        {
            callbacks[profileId] = callback;
        }

        public static void Remove(int profileId)
        {
            callbacks.TryRemove(profileId, out IRoomServiceCallback removedCallback);
        }

        public static void NotifyDeparture(
            IEnumerable<Player> remainingPlayers,
            string leavingUsername,
            bool isLobbyClosed)
        {
            if (isLobbyClosed)
            {
                Notify(remainingPlayers, callback => callback.NotifyRoomClosed());
            }
            else
            {
                Notify(remainingPlayers, callback => callback.NotifyPlayerLeft(leavingUsername));
            }
        }

        public static void Notify(IEnumerable<Player> players, Action<IRoomServiceCallback> notification)
        {
            foreach (Player player in players)
            {
                if (!callbacks.TryGetValue(player.ProfileId, out IRoomServiceCallback callback))
                {
                    continue;
                }

                try
                {
                    notification(callback);
                }
                catch (CommunicationException)
                {
                    Remove(player.ProfileId);
                }
                catch (TimeoutException)
                {
                    Remove(player.ProfileId);
                }
                catch (ObjectDisposedException)
                {
                    Remove(player.ProfileId);
                }
            }
        }
    }
}