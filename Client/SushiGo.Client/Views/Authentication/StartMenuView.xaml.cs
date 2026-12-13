using System;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using log4net;
using SushiGo.Client.Localization;
using SushiGo.Client.Properties;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;
using SushiGo.Client.Views.MainMenu;
using SushiGo.Client.Views.Shared;

namespace SushiGo.Client.Views.Authentication
{

    public partial class StartMenuView : UserControl
    {
        private static readonly ILog logger =
            LogManager.GetLogger(typeof(StartMenuView));

        public StartMenuView()
        {
            InitializeComponent();
        }

        private void LogInButton_Click(object sender, RoutedEventArgs e)
        {
            ViewNavigator.Show(new LogInMenuView());
        }

        private async void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            GuestButton.IsEnabled = false;
            await LogInAsGuestAsync();
            GuestButton.IsEnabled = true;
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void LanguageButton_Click(object sender, RoutedEventArgs e)
        {
            LanguageManager.ToggleLanguage();
            ViewNavigator.Show(new StartMenuView());
        }

        private static async Task LogInAsGuestAsync()
        {
            AccountServiceClient client = new AccountServiceClient();

            try
            {
                LogInResult result = await client.LogInAsGuestAsync();
                ShowGuestLogInResult(result);
            }
            catch (Exception ex) when (ex is CommunicationException || ex is TimeoutException)
            {
                logger.Error("Could not log in as guest", ex);
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
            finally
            {
                ServiceClientCloser.Close(client);
            }
        }

        private static void ShowGuestLogInResult(LogInResult result)
        {
            if (result.Status == LogInStatus.Success)
            {
                SessionStore.Start(result, isGuest: true);
                ViewNavigator.Show(new MainMenuView());
            }
            else
            {
                MessageBox.Show(Strings.TooManyGuestLogInsMessage);
            }
        }
    }
}
