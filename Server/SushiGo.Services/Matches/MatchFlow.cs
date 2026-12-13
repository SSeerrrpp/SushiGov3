using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using log4net;
using SushiGo.DataAccess;
using SushiGo.DataAccess.Models;
using SushiGo.Logic;
using SushiGo.Logic.Accounts;
using SushiGo.Logic.Lobbies;
using SushiGo.Logic.Matches;
using SushiGo.Services.Contracts;
using SushiGo.Services.Rooms;

namespace SushiGo.Services.Matches
{
    public class MatchFlow
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(MatchFlow));

        private const int MillisecondsPerSecond = 1000;

        private readonly object flowLock = new object();

        private readonly Match match;

        private readonly ProfileStatsDao profileStatsDao = new ProfileStatsDao();

        private readonly HashSet<int> readyScreens = new HashSet<int>();

        private MatchPhase phase = MatchPhase.WaitingForScreens;

        private Timer timer;

        private int timerVersion;

        public MatchFlow(Match match)
        {
            this.match = match;
        }

        public string RoomCode => match.RoomCode;

        public bool HasPlayer(int profileId)
        {
            return match.SeatedPlayers.Any(player => player.ProfileId == profileId);
        }

        public void Start()
        {
            lock (flowLock)
            {
                Schedule(GameRules.MatchScreenWaitSeconds);
            }
        }

        public void ReportScreenReady(int profileId)
        {
            lock (flowLock)
            {
                if (phase != MatchPhase.WaitingForScreens || !HasPlayer(profileId))
                {
                    return;
                }

                readyScreens.Add(profileId);

                if (AreAllScreensReady())
                {
                    BeginMatch();
                }
            }
        }

        public void SelectCard(int profileId, string cardKey)
        {
            lock (flowLock)
            {
                if (phase != MatchPhase.PlayingTurn || !match.TrySelectCard(profileId, cardKey))
                {
                    return;
                }

                NotifyReadyChanged(profileId, true);

                if (match.IsTurnComplete)
                {
                    ResolveTurn();
                }
            }
        }

        public void ClearSelection(int profileId)
        {
            lock (flowLock)
            {
                if (phase == MatchPhase.PlayingTurn && match.TryClearSelection(profileId))
                {
                    NotifyReadyChanged(profileId, false);
                }
            }
        }

        public void MarkAway(int profileId)
        {
            lock (flowLock)
            {
                if (phase == MatchPhase.Finished || !match.TryMarkAway(profileId))
                {
                    return;
                }

                readyScreens.Add(profileId);
                string username = FindUsername(profileId);
                Notify(callback => callback.NotifyPlayerAway(username));
                ContinueWithoutPlayer();
            }
        }

        private void OnTimerElapsed(object state)
        {
            try
            {
                lock (flowLock)
                {
                    if ((int)state == timerVersion)
                    {
                        ContinueAfterTimer();
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error("Unexpected error in the match timer", ex);
            }
        }

        private void ContinueAfterTimer()
        {
            if (phase == MatchPhase.WaitingForScreens)
            {
                BeginMatch();
            }
            else if (phase == MatchPhase.PlayingTurn || phase == MatchPhase.LastCardPause)
            {
                ResolveTurn();
            }
        }

        private void ContinueWithoutPlayer()
        {
            if (match.ConnectedPlayerCount < GameRules.MinPlayersPerRoom)
            {
                Cancel();
            }
            else if (phase == MatchPhase.WaitingForScreens && AreAllScreensReady())
            {
                BeginMatch();
            }
            else if (phase == MatchPhase.PlayingTurn && match.IsTurnComplete)
            {
                ResolveTurn();
            }
        }

        private void BeginMatch()
        {
            List<Player> missingPlayers = match.SeatedPlayers
                .Where(player => !readyScreens.Contains(player.ProfileId))
                .ToList();

            foreach (Player player in missingPlayers)
            {
                match.TryMarkAway(player.ProfileId);
                Notify(callback => callback.NotifyPlayerAway(player.Username));
            }

            if (match.ConnectedPlayerCount < GameRules.MinPlayersPerRoom)
            {
                Cancel();
                return;
            }

            StartRound();
        }

        private void StartRound()
        {
            match.StartRound();
            StartTurn();
        }

        private void StartTurn()
        {
            bool isLastCard = match.IsLastCard;
            int seconds = isLastCard ? GameRules.LastCardDelaySeconds : match.TurnTimeSeconds;
            phase = isLastCard ? MatchPhase.LastCardPause : MatchPhase.PlayingTurn;

            foreach (Player player in match.SeatedPlayers)
            {
                TurnState turn = MatchContractMapper.ToTurnState(match, player.ProfileId, seconds);
                RoomCallbackRegistry.Notify(new[] { player }, callback => callback.NotifyTurnStarted(turn));
            }

            Schedule(seconds);
        }

        private void ResolveTurn()
        {
            CancelTimer();

            if (!match.TryResolveTurn(match.TurnNumber, out List<PlayedCard> playedCards))
            {
                return;
            }

            List<RevealedCard> revealedCards = MatchContractMapper.ToRevealedCards(playedCards);
            Notify(callback => callback.NotifyCardsRevealed(revealedCards));

            if (match.IsRoundOver)
            {
                EndRound();
            }
            else
            {
                StartTurn();
            }
        }

        private void EndRound()
        {
            List<RoundScore> scores = match.ScoreRound();
            RoundResult result = MatchContractMapper.ToRoundResult(match.RoundNumber, scores);
            Notify(callback => callback.NotifyRoundScored(result));

            if (match.IsMatchOver)
            {
                EndMatch();
            }
            else
            {
                StartRound();
            }
        }

        private void EndMatch()
        {
            List<MatchStanding> standings = match.FinishMatch();
            MatchResult result = MatchContractMapper.ToMatchResult(standings);
            Notify(callback => callback.NotifyMatchEnded(result));
            Finish();
            SaveStatistics(standings);
        }

        private void Cancel()
        {
            Notify(callback => callback.NotifyMatchCancelled());
            Finish();
        }

        private void SaveStatistics(List<MatchStanding> standings)
        {
            List<PlayerFinalScore> scores = standings
                .Where(standing => !Player.IsGuestProfileId(standing.ProfileId))
                .Select(standing => new PlayerFinalScore
                {
                    ProfileId = standing.ProfileId,
                    Points = standing.TotalPoints,
                    IsWinner = standing.IsWinner
                })
                .ToList();

            try
            {
                profileStatsDao.RecordMatchScores(scores);
            }
            catch (DataException ex)
            {
                logger.Error($"Could not save the statistics of room {RoomCode}", ex);
            }
        }

        private void Finish()
        {
            phase = MatchPhase.Finished;
            CancelTimer();
            MatchFlowRegistry.Remove(RoomCode);
            LobbyRegistry.EndMatch(RoomCode);
        }

        private void Schedule(int seconds)
        {
            CancelTimer();

            if (phase == MatchPhase.Finished)
            {
                return;
            }

            timer = new Timer(OnTimerElapsed, timerVersion, seconds * MillisecondsPerSecond, Timeout.Infinite);
        }

        private void CancelTimer()
        {
            timerVersion++;
            timer?.Dispose();
            timer = null;
        }

        private bool AreAllScreensReady()
        {
            return match.SeatedPlayers.All(player => readyScreens.Contains(player.ProfileId));
        }

        private string FindUsername(int profileId)
        {
            return match.SeatedPlayers.First(player => player.ProfileId == profileId).Username;
        }

        private void NotifyReadyChanged(int profileId, bool isReady)
        {
            string username = FindUsername(profileId);
            Notify(callback => callback.NotifyPlayerReadyChanged(username, isReady));
        }

        private void Notify(Action<IRoomServiceCallback> notification)
        {
            RoomCallbackRegistry.Notify(match.SeatedPlayers, notification);
        }
    }
}
