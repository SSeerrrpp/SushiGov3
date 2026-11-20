using System.ComponentModel;
using System.Windows;
using SushiGo.Client.ServiceAccess;

namespace SushiGo.Client.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ViewNavigator.NavigateTo(new LogInMenuView());
        }

        private void MainWindow_Closing(object sender, CancelEventArgs e)
        {
            RoomConnectionStore.Leave();
        }
    }
}
