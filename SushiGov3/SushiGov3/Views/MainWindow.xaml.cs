using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SushiGov3.Debugging;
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

        private void DebugButton_Click(object sender, RoutedEventArgs e)
        {
            DebugWindow openDebugWindow = OwnedWindows.OfType<DebugWindow>().FirstOrDefault();

            if (openDebugWindow != null)
            {
                openDebugWindow.Activate();
                return;
            }

            DebugWindow debugWindow = new DebugWindow { Owner = this };
            debugWindow.Show();
        }
    }
}
