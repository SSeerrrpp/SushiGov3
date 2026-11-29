using System.Collections.Generic;
using System.ServiceModel;

namespace SushiGo.Services.Contracts
{
    public interface IRoomServiceCallback
    {
        [OperationContract(IsOneWay = true)]
        void NotifyPlayerJoined(RoomPlayer player);

        [OperationContract(IsOneWay = true)]
        void NotifyPlayerLeft(string username);

        [OperationContract(IsOneWay = true)]
        void NotifyRoomClosed();

        [OperationContract(IsOneWay = true)]
        void NotifyMatchStarting(MatchSetup setup);

        [OperationContract(IsOneWay = true)]
        void NotifyTurnStarted(TurnState turn);

        [OperationContract(IsOneWay = true)]
        void NotifyPlayerReadyChanged(string username, bool isReady);

        [OperationContract(IsOneWay = true)]
        void NotifyCardsRevealed(List<RevealedCard> cards);

        [OperationContract(IsOneWay = true)]
        void NotifyRoundScored(RoundResult result);

        [OperationContract(IsOneWay = true)]
        void NotifyMatchEnded(MatchResult result);

        [OperationContract(IsOneWay = true)]
        void NotifyPlayerAway(string username);

        [OperationContract(IsOneWay = true)]
        void NotifyMatchCancelled();

        [OperationContract(IsOneWay = true)]
        void NotifyChatMessage(string username, string message);
    }
}
