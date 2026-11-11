using System.Windows;
using System.Windows.Controls;

namespace SushiGov3.Views
{
    public static class ViewNavigator
    {
        public static void NavigateTo(UserControl currentView, UserControl nextView)
        {
            if (Window.GetWindow(currentView) is MainWindow window)
            {
                window.NavigateTo(nextView);
            }
        }
    }
}
