using System.Windows;
using System.Windows.Controls;
using SushiGov3.Properties;
using SushiGov3.SushiGoServer;
using SushiGov3.Views;

namespace SushiGov3.ServiceAccess
{
    public static class ServiceErrorReporter
    {
        public static void Report(UserControl currentView, ServiceErrorCode errorCode)
        {
            if (errorCode == ServiceErrorCode.SessionExpired)
            {
                MessageBox.Show(Strings.SessionExpiredMessage);
                ViewNavigator.NavigateTo(currentView, new LogInMenuView());
            }
            else
            {
                MessageBox.Show(Strings.UnexpectedErrorMessage);
            }
        }
    }
}
