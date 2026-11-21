using System.Windows;
using System.Windows.Controls;

namespace SushiGo.Client.Views
{
    public static class ViewNavigator
    {
        public static void Show(UserControl nextView)
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.MainContent.Content = nextView;
            }
        }
    }
}