using System.Windows;
using SushiGo.Client.Properties;
using SushiGo.Client.SushiGoServer;
using SushiGo.Client.Views.Authentication;

namespace SushiGo.Client.Views.Shared
{
    public static class ServiceErrorReporter
    {
        public static void Report(ServiceErrorCode errorCode)
        {
            if (errorCode == ServiceErrorCode.SessionExpired)
            {
                MessageBox.Show(Strings.SessionExpiredMessage);
                ViewNavigator.Show(new LogInMenuView());
            }
            else if (errorCode == ServiceErrorCode.GuestNotAllowed)
            {
                MessageBox.Show(Strings.GuestNotAllowedMessage);
            }
            else
            {
                MessageBox.Show(Strings.UnexpectedErrorMessage);
            }
        }
    }
}
