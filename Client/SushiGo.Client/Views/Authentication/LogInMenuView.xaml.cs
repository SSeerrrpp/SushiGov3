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
    public partial class LogInMenuView : UserControl
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(LogInMenuView));

        public LogInMenuView()
        {
            InitializeComponent();
        }

        private void LanguageButton_Click(object sender, RoutedEventArgs e)
        {
            LanguageManager.ToggleLanguage();
            ViewNavigator.Show(new LogInMenuView());
        }

        private async void LogInButton_Click(object sender, RoutedEventArgs e)
        {
            string identifier = IdentifierInput.Text.Trim();
            string password = PasswordInput.Password;

            if (string.IsNullOrEmpty(identifier) || string.IsNullOrEmpty(password))
            {
                StatusMessage.Content = Strings.EmptyFieldsMessage;
            }
            else
            {
                StatusMessage.Content = string.Empty;
                LogInButton.IsEnabled = false;
                await LogInAsync(identifier, password);
                LogInButton.IsEnabled = true;
            }
        }

        private async Task LogInAsync(string identifier, string password)
        {
            AccountServiceClient client = new AccountServiceClient();

            try
            {
                LogInResult result = await client.LogInAsync(identifier, password);
                ShowLogInResult(result, identifier);
            }
            catch (FaultException<ServiceFault> fault)
            {
                logger.Error("Could not log in", fault);
                StatusMessage.Content = Strings.ServerConnectionErrorMessage;
            }
            catch (CommunicationException ex)
            {
                logger.Error("Could not log in", ex);
                StatusMessage.Content = Strings.ServerConnectionErrorMessage;
            }
            catch (TimeoutException ex)
            {
                logger.Error("Could not log in", ex);
                StatusMessage.Content = Strings.ServerConnectionErrorMessage;
            }
            finally
            {
                ServiceClientCloser.Close(client);
            }
        }

        private void ShowLogInResult(LogInResult result, string identifier)
        {
            switch (result.Status)
            {
                case LogInStatus.Success:
                    SessionStore.Start(result, isGuest: false);
                    ViewNavigator.Show(new MainMenuView());
                    break;
                case LogInStatus.AccountDeactivated:
                    StatusMessage.Content = Strings.AccountDeactivatedMessage;
                    break;
                case LogInStatus.AccountNotVerified:
                    MessageBox.Show(Strings.AccountNotVerifiedMessage);
                    ViewNavigator.Show(new VerifyAccountView(identifier));
                    break;
                case LogInStatus.TooManyAttempts:
                    StatusMessage.Content = Strings.TooManyLogInAttemptsMessage;
                    break;
                default:
                    StatusMessage.Content = Strings.InvalidCredentialsMessage;
                    break;
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            ViewNavigator.Show(new RegisterMenuView());
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ViewNavigator.Show(new StartMenuView());
        }

        private void LogInMenuView_Loaded(object sender, RoutedEventArgs e)
        {
            IdentifierInput.Focus();
        }
    }
}
