using System;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SushiGov3.Localization;
using SushiGov3.Properties;
using SushiGov3.ServiceAccess;
using SushiGov3.SushiGoServer;

namespace SushiGov3.Views
{
    public partial class MainMenuView : UserControl
    {
        public MainMenuView()
        {
            InitializeComponent();
            UsernameText.Text = SessionStore.Username;
        }

        private void ChangeLanguageButton_Click(object sender, RoutedEventArgs e)
        {
            LanguageManager.ToggleLanguage();
            ShowView(new MainMenuView());
        }

        private async void CreateRoomButton_Click(object sender, RoutedEventArgs e)
        {
            CreateRoomButton.IsEnabled = false;
            await CreateRoomAsync();
            CreateRoomButton.IsEnabled = true;
        }

        private async void JoinRoomInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter)
            {
                return;
            }

            string roomCode = JoinRoomInput.Text.Trim();

            if (string.IsNullOrEmpty(roomCode))
            {
                return;
            }

            JoinRoomInput.IsEnabled = false;
            await JoinRoomAsync(roomCode);
            JoinRoomInput.IsEnabled = true;
        }

        private void StatisticsButton_Click(object sender, RoutedEventArgs e)
        {
            ShowView(new StatisticsView());
        }

        private void EditProfileButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Navigate to the edit profile view.
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void ShowView(UserControl nextView)
        {
            if (Window.GetWindow(this) is MainWindow mainWindow)
            {
                mainWindow.NavigateTo(nextView);
            }
        }

        private async Task CreateRoomAsync()
        {
            RoomServiceClient client = RoomConnectionStore.Open();

            try
            {
                CreateRoomResult result = await client.CreateRoomAsync(SessionStore.SessionToken);
                ShowCreateRoomResult(result);
            }
            catch (FaultException<ServiceFault> fault)
            {
                RoomConnectionStore.Close();
                ShowServiceError(fault.Detail.ErrorCode);
            }
            catch (CommunicationException)
            {
                RoomConnectionStore.Close();
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
            catch (TimeoutException)
            {
                RoomConnectionStore.Close();
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
        }

        private void ShowCreateRoomResult(CreateRoomResult result)
        {
            if (result.Status == CreateRoomStatus.Success)
            {
                ShowView(new RoomView(result.RoomCode));
                return;
            }

            RoomConnectionStore.Close();
            MessageBox.Show(Strings.AlreadyInRoomMessage);
        }

        private void ShowServiceError(ServiceErrorCode errorCode)
        {
            if (errorCode == ServiceErrorCode.SessionExpired)
            {
                MessageBox.Show(Strings.SessionExpiredMessage);
                ShowView(new LogInMenuView());
                return;
            }

            MessageBox.Show(Strings.UnexpectedErrorMessage);
        }

        private async Task JoinRoomAsync(string roomCode)
        {
            RoomServiceClient client = RoomConnectionStore.Open();

            try
            {
                JoinRoomStatus status = await client.JoinRoomAsync(SessionStore.SessionToken, roomCode);
                ShowJoinRoomStatus(status, roomCode);
            }
            catch (FaultException<ServiceFault> fault)
            {
                RoomConnectionStore.Close();
                ShowServiceError(fault.Detail.ErrorCode);
            }
            catch (CommunicationException)
            {
                RoomConnectionStore.Close();
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
            catch (TimeoutException)
            {
                RoomConnectionStore.Close();
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
        }

        private void ShowJoinRoomStatus(JoinRoomStatus status, string roomCode)
        {
            switch (status)
            {
                case JoinRoomStatus.Success:
                    ShowView(new RoomView(roomCode));
                    return;
                case JoinRoomStatus.RoomFull:
                    MessageBox.Show(Strings.RoomFullMessage);
                    break;
                case JoinRoomStatus.AlreadyInRoom:
                    MessageBox.Show(Strings.AlreadyInRoomMessage);
                    break;
                default:
                    MessageBox.Show(Strings.RoomNotFoundMessage);
                    break;
            }

            RoomConnectionStore.Close();
        }
    }
}
