using System.Windows;
using System.Windows.Controls;
using SushiGov3.ServiceAccess;

namespace SushiGov3.Views
{
    public partial class RoomView : UserControl
    {
        public RoomView()
        {
            InitializeComponent();
            PlayerOneText.Text = SessionStore.Username;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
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
