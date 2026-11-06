using System;
using System.ServiceModel;
using System.Windows;
using System.Windows.Controls;
using SushiGov3.Properties;
using SushiGov3.ServiceAccess;

namespace SushiGov3.Views
{
    public partial class RoomView : UserControl
    {
        public RoomView(string roomCode)
        {
            InitializeComponent();
            RoomCodeText.Text = string.Format(Strings.RoomCodeText, roomCode);
            PlayerOneText.Text = SessionStore.Username;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            LeaveRoom();
            ShowView(new MainMenuView());
        }

        private static void LeaveRoom()
        {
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