using System.Windows;

namespace SushiGo.Client.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ViewNavigator.NavigateTo(new LogInMenuView());
        }
    }
}
