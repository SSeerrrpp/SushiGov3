using System.Windows;
using System.Windows.Controls;
using SushiGov3.Properties;

namespace SushiGov3.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            NavigateTo(new LogInMenuView());
        }

        public void NavigateTo(UserControl nextView)
        {
            Title = Strings.WindowTitle;
            MainContent.Content = nextView;
        }
    }
}
