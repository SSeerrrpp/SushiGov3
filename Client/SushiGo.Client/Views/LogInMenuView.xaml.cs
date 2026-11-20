using System;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using SushiGo.Client.Localization;
using SushiGo.Client.Properties;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;

namespace SushiGo.Client.Views
{
    public partial class LogInMenuView : UserControl
    {
        public LogInMenuView()
        {
            InitializeComponent();
        }

        private void ChangeLanguageButton_Click(object sender, RoutedEventArgs e)
        {
            LanguageManager.ToggleLanguage();
            ViewNavigator.NavigateTo(new LogInMenuView());
        }

        private async void LogInButton_Click(object sender, RoutedEventArgs e)
        {
            string identifier = UsernameInput.Text.Trim();
            string password = PasswordInput.Password;

            if (string.IsNullOrEmpty(identifier) || string.IsNullOrEmpty(password))
            {
                StatusLabel.Content = Strings.EmptyFieldsMessage;
            }
            else
            {
                StatusLabel.Content = string.Empty;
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
            catch (FaultException<ServiceFault>)
            {
                StatusLabel.Content = Strings.ServerConnectionErrorMessage;
            }
            catch (CommunicationException)
            {
                StatusLabel.Content = Strings.ServerConnectionErrorMessage;
            }
            catch (TimeoutException)
            {
                StatusLabel.Content = Strings.ServerConnectionErrorMessage;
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
                    SessionStore.Start(result.SessionToken, result.Username, result.FavoriteColor, result.AvatarId);
                    ViewNavigator.NavigateTo(new MainMenuView());
                    break;
                case LogInStatus.AccountDeactivated:
                    StatusLabel.Content = Strings.AccountDeactivatedMessage;
                    break;
                case LogInStatus.AccountNotVerified:
                    MessageBox.Show(Strings.AccountNotVerifiedMessage);
                    ViewNavigator.NavigateTo(new VerifyAccountView(identifier));
                    break;
                default:
                    StatusLabel.Content = Strings.InvalidCredentialsMessage;
                    break;
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            ViewNavigator.NavigateTo(new RegisterMenuView());
        }
    }
}
