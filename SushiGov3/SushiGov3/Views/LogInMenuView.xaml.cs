using System;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using SushiGov3.Localization;
using SushiGov3.Properties;
using SushiGov3.ServiceAccess;
using SushiGov3.SushiGoServer;

namespace SushiGov3.Views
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
            ShowView(new LogInMenuView());
        }

        private async void LogInButton_Click(object sender, RoutedEventArgs e)
        {
            string identifier = UsernameInput.Text.Trim();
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

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            ShowView(new RegisterMenuView());
        }

        private void ShowView(UserControl nextView)
        {
            if (Window.GetWindow(this) is MainWindow mainWindow)
            {
                mainWindow.NavigateTo(nextView);
            }
        }

        private async Task LogInAsync(string identifier, string password)
        {
            AccountServiceClient client = new AccountServiceClient();

            try
            {
                LogInResult result = await client.LogInAsync(identifier, password);
                ShowLogInResult(result);
            }
            catch (FaultException<ServiceFault>)
            {
                StatusMessage.Content = Strings.ServerConnectionErrorMessage;
            }
            catch (CommunicationException)
            {
                StatusMessage.Content = Strings.ServerConnectionErrorMessage;
            }
            catch (TimeoutException)
            {
                StatusMessage.Content = Strings.ServerConnectionErrorMessage;
            }
            finally
            {
                ServiceClientCloser.Close(client);
            }
        }

        private void ShowLogInResult(LogInResult result)
        {
            switch (result.Status)
            {
                case LogInStatus.Success:
                    SessionStore.Start(result.SessionToken, result.Username);
                    ShowView(new MainMenuView());
                    break;
                case LogInStatus.AccountDeactivated:
                    StatusMessage.Content = Strings.AccountDeactivatedMessage;
                    break;
                default:
                    StatusMessage.Content = Strings.InvalidCredentialsMessage;
                    break;
            }
        }
    }
}
