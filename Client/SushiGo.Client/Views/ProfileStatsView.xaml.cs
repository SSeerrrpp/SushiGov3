using System.Windows;
using System.Windows.Controls;
using SushiGo.Client.ServiceAccess;

namespace SushiGo.Client.Views
{
    public partial class ProfileStatsView : UserControl
    {
        public ProfileStatsView()
        {
            InitializeComponent();
            UsernameText.Text = SessionStore.Username;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ViewNavigator.NavigateTo(new MainMenuView());
        }
    }
}
