using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using log4net;
using SushiGo.Client.Properties;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;
using SushiGo.Client.Views.MainMenu;
using SushiGo.Client.Views.Match;
using SushiGo.Client.Views.Shared;

namespace SushiGo.Client.Views.Room
{
    public partial class RoomView : UserControl
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(RoomView));

        private const int HostSlotIndex = 0;

        private const int CopiedPopupMilliseconds = 1500;

        private const int DefaultRoundsPerMatch = 3;

        private const int DefaultTurnTimeSeconds = 15;

        private static readonly Dictionary<StartMatchStatus, string> StartMatchMessageKeys =
            new Dictionary<StartMatchStatus, string>
            {
                { StartMatchStatus.NotHost, nameof(Strings.NotHostMessage) },
                { StartMatchStatus.NotEnoughPlayers, nameof(Strings.NotEnoughPlayersMessage) },
                { StartMatchStatus.InvalidSettings, nameof(Strings.InvalidMatchSettingsMessage) },
                { StartMatchStatus.MatchInProgress, nameof(Strings.MatchInProgressMessage) }
            };

        private readonly string roomCode;

        private readonly List<RoomPlayer> players;

        private readonly PlayerSlotView[] playerSlots;

        private readonly TimedPopup copiedPopup;

        private int selectedRounds = DefaultRoundsPerMatch;

        private int selectedTurnTimeSeconds = DefaultTurnTimeSeconds;

        public RoomView(string roomCode, IEnumerable<RoomPlayer> roomPlayers, bool isHost)
        {
            InitializeComponent();
            this.roomCode = roomCode;
            players = new List<RoomPlayer>(roomPlayers);
            playerSlots = new[] { PlayerOneSlotView, PlayerTwoSlotView, PlayerThreeSlotView, PlayerFourSlotView };
            copiedPopup = new TimedPopup(CopiedPopup, TimeSpan.FromMilliseconds(CopiedPopupMilliseconds));
            ShowRoom(isHost);
            ShowPlayers();
            SubscribeToRoomEvents();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            LeaveRoom();
            ViewNavigator.Show(new MainMenuView());
        }

        private void CopyRoomCodeButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Clipboard.SetText(roomCode);
                copiedPopup.Show();
            }
            catch (COMException ex)
            {
                logger.Warn($"Could not copy room code {roomCode} to the clipboard", ex);
            }
        }

        private async void StartGameButton_Click(object sender, RoutedEventArgs e)
        {
            StartGameButton.IsEnabled = false;
            await StartMatchAsync();
            StartGameButton.IsEnabled = true;
        }

        private void GameSettingsButton_Click(object sender, RoutedEventArgs e)
        {
            ShowRoomSettingsOverlay();
        }

        private void RoomSettingsView_Saved(object sender, EventArgs e)
        {
            selectedRounds = RoomSettingsView.SelectedRounds;
            selectedTurnTimeSeconds = RoomSettingsView.SelectedTurnTimeSeconds;
            HideRoomSettingsOverlay();
        }

        private void RoomSettingsView_Cancelled(object sender, EventArgs e)
        {
            HideRoomSettingsOverlay();
        }

        private async void PlayerSlotView_InviteRequested(object sender, EventArgs e)
        {
            ShowOverlay(InviteFriendsOverlay);
            await InviteFriendsView.ActivateAsync();
        }

        private void InviteFriendsView_Closed(object sender, EventArgs e)
        {
            InviteFriendsView.Deactivate();
            HideOverlay(InviteFriendsOverlay);
        }

        private void ShowRoomSettingsOverlay()
        {
            ShowOverlay(RoomSettingsOverlay);
            RoomSettingsView.Activate(selectedRounds, selectedTurnTimeSeconds);
        }

        private void HideRoomSettingsOverlay()
        {
            RoomSettingsView.Deactivate();
            HideOverlay(RoomSettingsOverlay);
            GameSettingsButton.Focus();
        }

        private void ShowOverlay(UIElement overlay)
        {
            SetRoomControlsEnabled(false);
            overlay.Visibility = Visibility.Visible;
        }

        private void HideOverlay(UIElement overlay)
        {
            overlay.Visibility = Visibility.Collapsed;
            SetRoomControlsEnabled(true);
        }

        private void SetRoomControlsEnabled(bool isEnabled)
        {
            CancelButton.IsEnabled = isEnabled;
            CopyRoomCodeButton.IsEnabled = isEnabled;
            StartGameButton.IsEnabled = isEnabled;
            GameSettingsButton.IsEnabled = isEnabled;
        }

        private void ShowRoom(bool isHost)
        {
            RoomTitleText.Text = string.Format(Strings.RoomTitleText, players[HostSlotIndex].Username);
            RoomCodeText.Text = roomCode;
            CancelButton.Content = isHost ? Strings.CancelButtonText : Strings.ExitButtonText;
            HostControlsPanel.Visibility = isHost ? Visibility.Visible : Visibility.Collapsed;
            WaitingForHostText.Visibility = isHost ? Visibility.Collapsed : Visibility.Visible;
        }

        private void ShowPlayers()
        {
            for (int slotIndex = 0; slotIndex < playerSlots.Length; slotIndex++)
            {
                if (slotIndex < players.Count)
                {
                    playerSlots[slotIndex].ShowPlayer(players[slotIndex], slotIndex == HostSlotIndex);
                }
                else
                {
                    playerSlots[slotIndex].ShowEmpty();
                }
            }
        }

        private void SubscribeToRoomEvents()
        {
            RoomServiceCallback callback = RoomConnectionStore.Callback;

            if (callback != null)
            {
                callback.PlayerJoined += OnPlayerJoined;
                callback.PlayerLeft += OnPlayerLeft;
                callback.RoomClosed += OnRoomClosed;
                callback.MatchStarting += OnMatchStarting;
            }

            RoomConnectionStore.ConnectionLost += OnConnectionLost;
        }

        private void UnsubscribeFromRoomEvents()
        {
            RoomServiceCallback callback = RoomConnectionStore.Callback;

            if (callback != null)
            {
                callback.PlayerJoined -= OnPlayerJoined;
                callback.PlayerLeft -= OnPlayerLeft;
                callback.RoomClosed -= OnRoomClosed;
                callback.MatchStarting -= OnMatchStarting;
            }

            RoomConnectionStore.ConnectionLost -= OnConnectionLost;
        }

        private void OnPlayerJoined(RoomPlayer player)
        {
            players.Add(player);
            ShowPlayers();
        }

        private void OnPlayerLeft(string username)
        {
            players.RemoveAll(player => player.Username == username);
            ShowPlayers();
        }

        private void OnRoomClosed()
        {
            copiedPopup.Hide();
            UnsubscribeFromRoomEvents();
            RoomConnectionStore.Close();
            MessageBox.Show(Strings.RoomClosedMessage);
            ViewNavigator.Show(new MainMenuView());
        }

        private void OnMatchStarting(MatchSetup setup)
        {
            copiedPopup.Hide();
            UnsubscribeFromRoomEvents();
            ViewNavigator.Show(new MatchView(setup));
        }

        private void OnConnectionLost(object sender, EventArgs e)
        {
            Application.Current.Dispatcher.Invoke(ShowConnectionLost);
        }

        private void ShowConnectionLost()
        {
            copiedPopup.Hide();
            UnsubscribeFromRoomEvents();
            RoomConnectionStore.Close();
            MessageBox.Show(Strings.ServerConnectionErrorMessage);
            ViewNavigator.Show(new MainMenuView());
        }

        private void LeaveRoom()
        {
            copiedPopup.Hide();
            UnsubscribeFromRoomEvents();
            RoomConnectionStore.Leave();
        }

        private async Task StartMatchAsync()
        {
            RoomServiceClient client = RoomConnectionStore.Client;

            if (client == null)
            {
                return;
            }

            MatchSettings settings = new MatchSettings
            {
                TotalRounds = selectedRounds,
                TurnTimeSeconds = selectedTurnTimeSeconds
            };

            try
            {
                StartMatchStatus status = await client.StartMatchAsync(settings);
                ShowStartMatchResult(status);
            }
            catch (FaultException<ServiceFault> fault)
            {
                logger.Error($"Could not start the match in room {roomCode}", fault);
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (Exception ex) when (ex is CommunicationException || ex is TimeoutException)
            {
                logger.Error($"Could not start the match in room {roomCode}", ex);
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
        }

        private static void ShowStartMatchResult(StartMatchStatus status)
        {
            if (status == StartMatchStatus.Success)
            {
                return;
            }

            MessageBox.Show(Strings.ResourceManager.GetString(StartMatchMessageKeys[status], Strings.Culture));
        }
    }
}