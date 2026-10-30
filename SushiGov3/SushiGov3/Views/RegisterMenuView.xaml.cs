using System;
using System.Linq;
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
    public partial class RegisterMenuView : UserControl
    {
        public RegisterMenuView()
        {
            InitializeComponent();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ShowView(new LogInMenuView());
        }

        private void ChangeLanguageButton_Click(object sender, RoutedEventArgs e)
        {
            LanguageManager.ToggleLanguage();
            ShowView(new RegisterMenuView());
        }

        private async void CreateAccountButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameInput.Text.Trim();
            string email = EmailInput.Text.Trim();
            string password = PasswordInput.Password;
            string confirmPassword = ConfirmPasswordInput.Password;

            if (HasEmptyField(username, email, password, confirmPassword))
            {
                StatusMessage.Content = Strings.EmptyFieldsMessage;
                return;
            }

            if (password != confirmPassword)
            {
                StatusMessage.Content = Strings.PasswordsDoNotMatchMessage;
                return;
            }

            StatusMessage.Content = string.Empty;
            CreateAccountButton.IsEnabled = false;
            await AttemptRegistrationAsync(username, email, password);
        }

        private async Task AttemptRegistrationAsync(string username, string email, string password)
        {
            AccountServiceClient client = new AccountServiceClient();

            try
            {
                RegistrationStatus status = await client.AttemptRegistrationAsync(username, email, password);
                ShowRegistrationResult(status);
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
                CreateAccountButton.IsEnabled = true;
                ServiceClientCloser.Close(client);
            }
        }

        private void ShowRegistrationResult(RegistrationStatus status)
        {
            if (status == RegistrationStatus.Success)
            {
                MessageBox.Show(Strings.AccountCreatedMessage);
                ShowView(new LogInMenuView());
                return;
            }

            StatusMessage.Content = GetRegistrationErrorMessage(status);
        }

        private static string GetRegistrationErrorMessage(RegistrationStatus status)
        {
            switch (status)
            {
                case RegistrationStatus.InvalidUsername:
                    return Strings.InvalidUsernameMessage;
                case RegistrationStatus.InvalidEmail:
                    return Strings.InvalidEmailMessage;
                case RegistrationStatus.InvalidPassword:
                    return Strings.InvalidPasswordMessage;
                case RegistrationStatus.UsernameTaken:
                    return Strings.UsernameTakenMessage;
                case RegistrationStatus.EmailTaken:
                    return Strings.EmailTakenMessage;
                default:
                    return Strings.EmptyFieldsMessage;
            }
        }

        private void ShowView(UserControl nextView)
        {
            if (Window.GetWindow(this) is MainWindow mainWindow)
            {
                mainWindow.NavigateTo(nextView);
            }
        }

        private static bool HasEmptyField(params string[] fields)
        {
            return fields.Any(string.IsNullOrEmpty);
        }
    }
}
