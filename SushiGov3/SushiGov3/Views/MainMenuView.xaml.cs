using System.Windows;
using System.Windows.Controls;
using SushiGov3.Localization;
using SushiGov3.ServiceAccess;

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

        private void CreateRoomButton_Click(object sender, RoutedEventArgs e)
        {
            ShowView(new RoomView());
            // CreateRoom(Session.SessionToken);
        }

        private void StatisticsButton_Click(object sender, RoutedEventArgs e)
        {
            ShowView(new StatisticsView());
        }

        private void EditProfileButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Navigate to the edit profile view.
        }

        private void JoinRoomButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Show the room code input and join the room.
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {

        }

        /* private void CreateRoom(Guid sessionToken)
        {
            RoomServiceClient client = new RoomServiceClient();
            client.CreateRoomAsync(sessionToken);
            //TODO
        } */

        private void ShowView(UserControl nextView)
        {
            if (Window.GetWindow(this) is MainWindow mainWindow)
            {
                mainWindow.NavigateTo(nextView);
            }
        }

    }
}
