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

        private void SeeStatsButton_Click(object sender, RoutedEventArgs e)
        {
            ShowView(new ProfileStatsView());
        }

        /*private void CreateRoom(Guid sessionToken)
        {
            RoomServiceClient client = new RoomServiceClient();
            client.CreateRoomAsync(sessionToken);
            //TODO
        }*/


        private void ShowView(UserControl nextView)
        {
            if (Window.GetWindow(this) is MainWindow mainWindow)
            {
                mainWindow.NavigateTo(nextView);
            }
        }
    }
}
