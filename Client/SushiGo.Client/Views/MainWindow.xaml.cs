using System.ComponentModel;
using System.Windows;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.Views.Authentication;
using SushiGo.Client.Views.Shared;

namespace SushiGo.Client.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ViewNavigator.Show(new LogInMenuView());
        }

        private void MainWindow_Closing(object sender, CancelEventArgs e)
        {
            RoomConnectionStore.Leave();
        }
    }
}
