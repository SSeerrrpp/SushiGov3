using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.ServiceModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using SushiGov3.Properties;
using SushiGov3.ServiceAccess;
using SushiGov3.SushiGoServer;

namespace SushiGov3.Views
{
    public partial class RoomView : UserControl
    {
        private const int HostSlotIndex = 0;

        private const int CopiedPopupMilliseconds = 1500;

        private readonly string roomCode;

        private readonly List<RoomPlayer> players;

        private readonly PlayerSlotView[] playerSlots;

        private readonly DispatcherTimer copiedPopupTimer;

        public RoomView(string roomCode, IEnumerable<RoomPlayer> roomPlayers, bool isHost)
        {
            InitializeComponent();
            this.roomCode = roomCode;
            players = new List<RoomPlayer>(roomPlayers);
            playerSlots = new[] { PlayerOneSlotView, PlayerTwoSlotView, PlayerThreeSlotView, PlayerFourSlotView };
            copiedPopupTimer = CreateCopiedPopupTimer();
            ShowRoom(isHost);
            ShowPlayers();
            SubscribeToRoomEvents();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            LeaveRoom();
            ShowView(new MainMenuView());
        }

        private void CopyRoomCodeButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Clipboard.SetText(roomCode);
                ShowCopiedPopup();
            }
            catch (COMException)
            {
                // TODO: Log that the room code could not be copied to the clipboard (standard 11).
            }
        }

        private DispatcherTimer CreateCopiedPopupTimer()
        {
            DispatcherTimer timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(CopiedPopupMilliseconds)
            };
            timer.Tick += OnCopiedPopupTimerTick;
            return timer;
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
            }
        }

        private void UnsubscribeFromRoomEvents()
        {
            RoomServiceCallback callback = RoomConnectionStore.Callback;

            if (callback != null)
            {
                callback.PlayerJoined -= OnPlayerJoined;
                callback.PlayerLeft -= OnPlayerLeft;
                callback.RoomClosed -= OnRoomClosed;
            }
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
            HideCopiedPopup();
            UnsubscribeFromRoomEvents();
            RoomConnectionStore.Close();
            MessageBox.Show(Strings.RoomClosedMessage);
            ShowView(new MainMenuView());
        }

        private void OnCopiedPopupTimerTick(object sender, EventArgs e)
        {
            HideCopiedPopup();
        }

        private void ShowCopiedPopup()
        {
            copiedPopupTimer.Stop();
            CopiedPopup.IsOpen = true;
            copiedPopupTimer.Start();
        }

        private void HideCopiedPopup()
        {
            copiedPopupTimer.Stop();
            CopiedPopup.IsOpen = false;
        }

        private void LeaveRoom()
        {
            HideCopiedPopup();
            UnsubscribeFromRoomEvents();

            try
            {
                RoomConnectionStore.Client.LeaveRoom();
            }
            catch (CommunicationException)
            {
                // TODO: Log that the server could not be told the player left (standard 11).
            }
            catch (TimeoutException)
            {
                // TODO: Log that the server could not be told the player left (standard 11).
            }
            finally
            {
                RoomConnectionStore.Close();
            }
        }

        private void ShowView(UserControl nextView)
        {
            if (Window.GetWindow(this) is MainWindow mainWindow)
            {
                mainWindow.NavigateTo(nextView);
            }
        }
    }
}