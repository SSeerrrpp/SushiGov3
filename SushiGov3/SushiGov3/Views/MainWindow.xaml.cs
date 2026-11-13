using System.Windows;

namespace SushiGov3.Views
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
