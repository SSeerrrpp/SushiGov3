using System;
using System.Collections.ObjectModel;
using SushiGo.Client.SushiGoServer;

namespace SushiGo.Client.ServiceAccess
{
    public class RoomServiceCallback : IRoomServiceCallback
    {
        public event Action<RoomPlayer> PlayerJoined;

        public event Action<string> PlayerLeft;

        public event Action RoomClosed;

        public event Action<MatchSetup> MatchStarting;

        public event Action<TurnState> TurnStarted;

        public event Action<string, bool> PlayerReadyChanged;

        public event Action<RevealedCard[]> CardsRevealed;

        public event Action<RoundResult> RoundScored;

        public event Action<MatchResult> MatchEnded;

        public event Action<string> PlayerAway;

        public event Action MatchCancelled;

        public ObservableCollection<ChatEntry> ChatEntries { get; } = new ObservableCollection<ChatEntry>();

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

        public void NotifyMatchStarting(MatchSetup setup)
        {
            MatchStarting?.Invoke(setup);
        }

        public void NotifyTurnStarted(TurnState turn)
        {
            TurnStarted?.Invoke(turn);
        }

        public void NotifyPlayerReadyChanged(string username, bool isReady)
        {
            PlayerReadyChanged?.Invoke(username, isReady);
        }

        public void NotifyCardsRevealed(RevealedCard[] cards)
        {
            CardsRevealed?.Invoke(cards);
        }

        public void NotifyRoundScored(RoundResult result)
        {
            RoundScored?.Invoke(result);
        }

        public void NotifyMatchEnded(MatchResult result)
        {
            MatchEnded?.Invoke(result);
        }

        public void NotifyPlayerAway(string username)
        {
            PlayerAway?.Invoke(username);
        }

        public void NotifyMatchCancelled()
        {
            MatchCancelled?.Invoke();
        }

        public void NotifyChatMessage(string username, string message)
        {
            ChatEntries.Add(new ChatEntry(username, message));
        }
    }
}
