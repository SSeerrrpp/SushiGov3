using System;
using SushiGo.Logic.Accounts;

namespace SushiGo.Logic.Lobbies
{
    public class PendingRoomInvitation
    {
        public PendingRoomInvitation(Player sender, int receiverProfileId, string roomCode, DateTime sentAt)
        {
            Sender = sender;
            ReceiverProfileId = receiverProfileId;
            RoomCode = roomCode;
            SentAt = sentAt;
        }

        public Player Sender { get; }

        public int ReceiverProfileId { get; }

        public string RoomCode { get; }

        public DateTime SentAt { get; }

        public DateTime ExpiresAt => SentAt.AddSeconds(GameRules.RoomInvitationLifetimeSeconds);

        public bool IsExpired(DateTime now)
        {
            return now >= ExpiresAt;
        }

        public int GetSecondsLeft(DateTime now)
        {
            return Math.Max(0, (int)Math.Ceiling((ExpiresAt - now).TotalSeconds));
        }
    }
}
