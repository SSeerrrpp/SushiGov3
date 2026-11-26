using System.Windows;
using System.Windows.Controls;
using SushiGo.Client.Views;

namespace SushiGo.Client.Views.Shared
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