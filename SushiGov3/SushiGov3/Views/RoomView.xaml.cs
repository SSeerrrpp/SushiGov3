using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Windows;
using System.Windows.Controls;
using SushiGov3.Properties;
using SushiGov3.ServiceAccess;

namespace SushiGov3.Views
{
    public partial class RoomView : UserControl
    {
        private readonly List<string> players;

        private readonly TextBlock[] playerSlots;

        public RoomView(string roomCode, IEnumerable<string> playerUsernames)
        {
            InitializeComponent();
            RoomCodeText.Text = string.Format(Strings.RoomCodeText, roomCode);
            players = new List<string>(playerUsernames);
            playerSlots = new[] { PlayerOneText, PlayerTwoText, PlayerThreeText, PlayerFourText };
            ShowPlayers();
            SubscribeToRoomEvents();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            LeaveRoom();
            ShowView(new MainMenuView());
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

        private void OnPlayerJoined(string username)
        {
            players.Add(username);
            ShowPlayers();
        }

        private void OnPlayerLeft(string username)
        {
            players.Remove(username);
            ShowPlayers();
        }

        private void OnRoomClosed()
        {
            UnsubscribeFromRoomEvents();
            RoomConnectionStore.Close();
            MessageBox.Show(Strings.RoomClosedMessage);
            ShowView(new MainMenuView());
        }

        private void ShowPlayers()
        {
            for (int slotIndex = 0; slotIndex < playerSlots.Length; slotIndex++)
            {
                playerSlots[slotIndex].Text = slotIndex < players.Count ? players[slotIndex] : string.Empty;
            }
        }

        private void LeaveRoom()
        {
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