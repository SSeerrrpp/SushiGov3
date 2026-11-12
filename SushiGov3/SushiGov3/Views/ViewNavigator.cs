using System.Windows;
using System.Windows.Controls;
using SushiGov3.Properties;

namespace SushiGov3.Views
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