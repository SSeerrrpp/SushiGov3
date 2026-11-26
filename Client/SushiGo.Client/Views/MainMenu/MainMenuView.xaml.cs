using System;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using log4net;
using SushiGo.Client.Localization;
using SushiGo.Client.Properties;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;
using SushiGo.Client.Views.Room;
using SushiGo.Client.Views.Shared;

namespace SushiGo.Client.Views.MainMenu
{
    public partial class MainMenuView : UserControl
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(MainMenuView));

        public MainMenuView()
        {
            InitializeComponent();
        }

        private void LanguageButton_Click(object sender, RoutedEventArgs e)
        {
            LanguageManager.ToggleLanguage();
            ViewNavigator.Show(new MainMenuView());
        }

        private async void CreateRoomButton_Click(object sender, RoutedEventArgs e)
        {
            CreateRoomButton.IsEnabled = false;
            await CreateRoomAsync();
            CreateRoomButton.IsEnabled = true;
        }

        private async void JoinRoomInput_KeyDown(object sender, KeyEventArgs e)
        {
            string roomCode = JoinRoomInput.Text.Trim();

            if (e.Key == Key.Enter && !string.IsNullOrEmpty(roomCode))
            {
                JoinRoomInput.IsEnabled = false;
                await JoinRoomAsync(roomCode);
                JoinRoomInput.IsEnabled = true;
            }
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            SessionStore.Clear();
            Application.Current.Shutdown();
        }

        private async Task CreateRoomAsync()
        {
            RoomServiceClient client = RoomConnectionStore.CreateClient();

            try
            {
                CreateRoomResult result = await client.CreateRoomAsync(SessionStore.SessionToken);
                ShowCreateRoomResult(result);
            }
            catch (FaultException<ServiceFault> fault)
            {
                logger.Error("Could not create a room", fault);
                RoomConnectionStore.Close();
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (CommunicationException ex)
            {
                logger.Error("Could not create a room", ex);
                RoomConnectionStore.Close();
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
            catch (TimeoutException ex)
            {
                logger.Error("Could not create a room", ex);
                RoomConnectionStore.Close();
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
        }

        private void ShowCreateRoomResult(CreateRoomResult result)
        {
            if (result.Status == CreateRoomStatus.Success)
            {
                ViewNavigator.Show(new RoomView(result.RoomCode, result.Players, isHost: true));
            }
            else
            {
                RoomConnectionStore.Close();
                MessageBox.Show(Strings.AlreadyInRoomMessage);
            }
        }

        private async Task JoinRoomAsync(string roomCode)
        {
            RoomServiceClient client = RoomConnectionStore.CreateClient();

            try
            {
                JoinRoomResult result = await client.JoinRoomAsync(SessionStore.SessionToken, roomCode);
                ShowJoinRoomResult(result, roomCode);
            }
            catch (FaultException<ServiceFault> fault)
            {
                logger.Error($"Could not join room {roomCode}", fault);
                RoomConnectionStore.Close();
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (CommunicationException ex)
            {
                logger.Error($"Could not join room {roomCode}", ex);
                RoomConnectionStore.Close();
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
            catch (TimeoutException ex)
            {
                logger.Error($"Could not join room {roomCode}", ex);
                RoomConnectionStore.Close();
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
        }

        private void ShowJoinRoomResult(JoinRoomResult result, string roomCode)
        {
            switch (result.Status)
            {
                case JoinRoomStatus.Success:
                    RoomView roomView = new RoomView(roomCode.ToUpperInvariant(), result.Players, isHost: false);
                    ViewNavigator.Show(roomView);
                    return;
                case JoinRoomStatus.RoomFull:
                    MessageBox.Show(Strings.RoomFullMessage);
                    break;
                case JoinRoomStatus.AlreadyInRoom:
                    MessageBox.Show(Strings.AlreadyInRoomMessage);
                    break;
                case JoinRoomStatus.MatchInProgress:
                    MessageBox.Show(Strings.MatchInProgressMessage);
                    break;
                default:
                    MessageBox.Show(Strings.RoomNotFoundMessage);
                    break;
            }

            RoomConnectionStore.Close();
        }
    }
}
