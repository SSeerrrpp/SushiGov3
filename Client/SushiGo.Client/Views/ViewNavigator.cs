using System.Windows;
using System.Windows.Controls;
using SushiGo.Client.Properties;

namespace SushiGo.Client.Views
{
    public static class ViewNavigator
    {
        public static void NavigateTo(UserControl nextView)
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.Title = Strings.WindowTitle;
                mainWindow.MainContent.Content = nextView;
            }
        }
    }
}