using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SushiGo.Logic;
using SushiGo.Logic.Accounts;
using SushiGo.Logic.Lobbies;
using SushiGo.Logic.Matches;

namespace SushiGo.Server.Tests.Logic.Lobbies
{
    [TestClass]
    public class LobbyRegistryTests
    {
        private const int HostId = 9001;

        private const int GuestId = 9002;

        private const int LatePlayerId = 9003;

        private const int RandomSeed = 2026;

        private string roomCode;

        [TestCleanup]
        public void CloseTestLobby()
        {
            LobbyRegistry.LeaveLobby(GuestId, out bool _);
            LobbyRegistry.LeaveLobby(HostId, out bool _);

            if (roomCode != null)
            {
                LobbyRegistry.EndMatch(roomCode);
            }
        }

        [TestMethod]
        public void StartMatch_HostWithGuest_ReturnsSuccess()
        {
            CreateLobbyWithGuest();

            StartLobbyMatchStatus status = StartDefaultMatch(HostId, out Match _);

            Assert.AreEqual(StartLobbyMatchStatus.Success, status);
        }

        [TestMethod]
        public void StartMatch_HostWithGuest_RegistersTheMatch()
        {
            CreateLobbyWithGuest();

            StartDefaultMatch(HostId, out Match match);

            MatchRegistry.TryGet(roomCode, out Match registeredMatch);
            Assert.AreSame(match, registeredMatch);
        }

        [TestMethod]
        public void StartMatch_Guest_ReturnsNotHost()
        {
            CreateLobbyWithGuest();

            StartLobbyMatchStatus status = StartDefaultMatch(GuestId, out Match _);

            Assert.AreEqual(StartLobbyMatchStatus.NotHost, status);
        }

        [TestMethod]
        public void StartMatch_HostAlone_ReturnsNotEnoughPlayers()
        {
            LobbyRegistry.TryCreateLobby(CreatePlayer(HostId), out Lobby _);

            StartLobbyMatchStatus status = StartDefaultMatch(HostId, out Match _);

            Assert.AreEqual(StartLobbyMatchStatus.NotEnoughPlayers, status);
        }

        [TestMethod]
        public void StartMatch_RoundsAboveMax_ReturnsInvalidSettings()
        {
            CreateLobbyWithGuest();
            MatchOptions options = new MatchOptions(GameRules.MaxRoundsPerMatch + 1, GameRules.DefaultTurnTimeSeconds);

            StartLobbyMatchStatus status = LobbyRegistry.StartMatch(
                HostId,
                options,
                new Random(RandomSeed),
                out Match _);

            Assert.AreEqual(StartLobbyMatchStatus.InvalidSettings, status);
        }

        [TestMethod]
        public void StartMatch_MatchAlreadyStarted_ReturnsMatchInProgress()
        {
            CreateLobbyWithGuest();
            StartDefaultMatch(HostId, out Match _);

            StartLobbyMatchStatus status = StartDefaultMatch(HostId, out Match _);

            Assert.AreEqual(StartLobbyMatchStatus.MatchInProgress, status);
        }

        [TestMethod]
        public void JoinLobby_MatchStarted_ReturnsMatchInProgress()
        {
            CreateLobbyWithGuest();
            StartDefaultMatch(HostId, out Match _);

            JoinLobbyStatus status = LobbyRegistry.JoinLobby(
                CreatePlayer(LatePlayerId),
                roomCode,
                out List<Player> _);

            Assert.AreEqual(JoinLobbyStatus.MatchInProgress, status);
        }

        [TestMethod]
        public void LeaveLobby_HostDuringMatch_KeepsTheRoomOpen()
        {
            CreateLobbyWithGuest();
            StartDefaultMatch(HostId, out Match _);

            LobbyRegistry.LeaveLobby(HostId, out bool isLobbyClosed);

            Assert.IsFalse(isLobbyClosed);
        }

        [TestMethod]
        public void EndMatch_HostStillInRoom_AllowsANewMatch()
        {
            CreateLobbyWithGuest();
            StartDefaultMatch(HostId, out Match _);

            LobbyRegistry.EndMatch(roomCode);

            Assert.AreEqual(StartLobbyMatchStatus.Success, StartDefaultMatch(HostId, out Match _));
        }

        [TestMethod]
        public void EndMatch_HostLeftDuringMatch_ClosesTheRoom()
        {
            CreateLobbyWithGuest();
            StartDefaultMatch(HostId, out Match _);
            LobbyRegistry.LeaveLobby(HostId, out bool _);

            LobbyRegistry.EndMatch(roomCode);

            JoinLobbyStatus status = LobbyRegistry.JoinLobby(
                CreatePlayer(LatePlayerId),
                roomCode,
                out List<Player> _);
            Assert.AreEqual(JoinLobbyStatus.LobbyNotFound, status);
        }

        [TestMethod]
        public void IsJoinable_OpenLobby_ReturnsTrue()
        {
            CreateLobbyWithGuest();

            bool isJoinable = LobbyRegistry.IsJoinable(roomCode);

            Assert.IsTrue(isJoinable);
        }

        [TestMethod]
        public void IsJoinable_MatchStarted_ReturnsFalse()
        {
            CreateLobbyWithGuest();
            StartDefaultMatch(HostId, out Match _);

            bool isJoinable = LobbyRegistry.IsJoinable(roomCode);

            Assert.IsFalse(isJoinable);
        }

        [TestMethod]
        public void FindLobbyCode_Guest_ReturnsRoomCode()
        {
            CreateLobbyWithGuest();

            string foundCode = LobbyRegistry.FindLobbyCode(GuestId);

            Assert.AreEqual(roomCode, foundCode);
        }

        private static Player CreatePlayer(int profileId)
        {
            return new Player(profileId, $"player{profileId}", "#2A9D8F", 1);
        }

        private static StartLobbyMatchStatus StartDefaultMatch(int profileId, out Match match)
        {
            MatchOptions options = new MatchOptions(GameRules.DefaultRoundsPerMatch, GameRules.DefaultTurnTimeSeconds);

            return LobbyRegistry.StartMatch(profileId, options, new Random(RandomSeed), out match);
        }

        private void CreateLobbyWithGuest()
        {
            LobbyRegistry.TryCreateLobby(CreatePlayer(HostId), out Lobby lobby);
            LobbyRegistry.JoinLobby(CreatePlayer(GuestId), lobby.Code, out List<Player> _);
            roomCode = lobby.Code;
        }
    }
}
