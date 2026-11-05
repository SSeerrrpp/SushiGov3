using SushiGov3.ServiceAccess;
using System.Windows;
using System.Windows.Controls;

namespace SushiGov3.Views
{

    public partial class StatisticsView : UserControl
    {
        public StatisticsView()
        {
            InitializeComponent();
            UsernameText.Text = SessionStore.Username;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ShowView(new MainMenuView());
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
