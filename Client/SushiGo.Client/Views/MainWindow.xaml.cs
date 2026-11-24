using System.ComponentModel;
using System.Windows;
using SushiGo.Client.Navigation;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.Views.Authentication;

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
