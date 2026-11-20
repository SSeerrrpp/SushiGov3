using System.Windows;
using SushiGo.Client.Properties;
using SushiGo.Client.SushiGoServer;
using SushiGo.Client.Views;

namespace SushiGo.Client.ServiceAccess
{
    public static class ServiceErrorReporter
    {
        public static void Report(ServiceErrorCode errorCode)
        {
            if (errorCode == ServiceErrorCode.SessionExpired)
            {
                MessageBox.Show(Strings.SessionExpiredMessage);
                ViewNavigator.NavigateTo(new LogInMenuView());
            }
            else
            {
                MessageBox.Show(Strings.UnexpectedErrorMessage);
            }
        }
    }
}
