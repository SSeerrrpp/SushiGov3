using System;
using System.Collections.Generic;
using System.Linq;
using SushiGo.Logic.Accounts;

namespace SushiGo.Logic.Lobbies
{
    public class RoomInvitationRegistry
    {
        private readonly List<PendingRoomInvitation> invitations = new List<PendingRoomInvitation>();
        private readonly object invitationsLock = new object();

        public bool TryAdd(Player sender, int receiverProfileId, string roomCode, DateTime now)
        {
            lock (invitationsLock)
            {
                RemoveExpired(now);

                if (invitations.Any(invitation => invitation.Sender.ProfileId == sender.ProfileId
                    && invitation.ReceiverProfileId == receiverProfileId
                    && invitation.RoomCode == roomCode))
                {
                    return false;
                }

                invitations.Add(new PendingRoomInvitation(sender, receiverProfileId, roomCode, now));
                return true;
            }
        }

        public List<PendingRoomInvitation> FindFor(int receiverProfileId, DateTime now)
        {
            lock (invitationsLock)
            {
                RemoveExpired(now);

                return invitations
                    .Where(invitation => invitation.ReceiverProfileId == receiverProfileId)
                    .ToList();
            }
        }

        private void RemoveExpired(DateTime now)
        {
            invitations.RemoveAll(invitation => invitation.IsExpired(now));
        }
    }
}
