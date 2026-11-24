using log4net;
using SushiGo.Client.Localization;
using SushiGo.Client.Properties;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;
using SushiGo.Client.Views.AccountSettings;
using System;
using System.Linq;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using SushiGo.Client.Localization;
using SushiGo.Client.Navigation;
using SushiGo.Client.Properties;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;

namespace SushiGo.Client.Views.Authentication
{
    public partial class RegisterMenuView : UserControl
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(RegisterMenuView));

        public RegisterMenuView()
        {
            InitializeComponent();
        }

        private void RegisterMenuView_Loaded(object sender, RoutedEventArgs e)
        {
            UsernameInput.Focus();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ViewNavigator.Show(new LogInMenuView());
        }

        private void LanguageButton_Click(object sender, RoutedEventArgs e)
        {
            LanguageManager.ToggleLanguage();
            ViewNavigator.Show(new RegisterMenuView());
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
            }
            else if (password != confirmPassword)
            {
                StatusMessage.Content = Strings.PasswordsDoNotMatchMessage;
            }
            else
            {
                StatusMessage.Content = string.Empty;
                CreateAccountButton.IsEnabled = false;
                await RegisterAsync(username, email, password);
                CreateAccountButton.IsEnabled = true;
            }
        }

        private static bool HasEmptyField(params string[] fields)
        {
            return fields.Any(string.IsNullOrEmpty);
        }

        private async Task RegisterAsync(string username, string email, string password)
        {
            AccountServiceClient client = new AccountServiceClient();

            try
            {
                RegistrationStatus status = await client.RegisterAsync(username, email, password);
                ShowRegistrationResult(status, email);
            }
            catch (FaultException<ServiceFault> fault)
            {
                logger.Error("Could not register a new account", fault);
                StatusMessage.Content = Strings.ServerConnectionErrorMessage;
            }
            catch (CommunicationException ex)
            {
                logger.Error("Could not register a new account", ex);
                StatusMessage.Content = Strings.ServerConnectionErrorMessage;
            }
            catch (TimeoutException ex)
            {
                logger.Error("Could not register a new account", ex);
                StatusMessage.Content = Strings.ServerConnectionErrorMessage;
            }
            finally
            {
                CreateAccountButton.IsEnabled = true;
                ServiceClientCloser.Close(client);
            }
        }

        private void ShowRegistrationResult(RegistrationStatus status, string email)
        {
            if (status == RegistrationStatus.Success)
            {
                MessageBox.Show(Strings.AccountCreatedMessage);
                ViewNavigator.Show(new VerifyAccountView(email));
            }
            else if (status == RegistrationStatus.VerificationEmailFailed)
            {
                MessageBox.Show(Strings.VerificationEmailFailedMessage);
                ViewNavigator.Show(new VerifyAccountView(email));
            }
            else
            {
                StatusMessage.Content = GetRegistrationErrorMessage(status);
            }
        }

        private static string GetRegistrationErrorMessage(RegistrationStatus status)
        {
            string message;
            switch (status)
            {
                case RegistrationStatus.InvalidUsername:
                    message = Strings.InvalidUsernameMessage;
                    break;
                case RegistrationStatus.InvalidEmail:
                    message = Strings.InvalidEmailMessage;
                    break;
                case RegistrationStatus.InvalidPassword:
                    message = Strings.InvalidPasswordMessage;
                    break;
                case RegistrationStatus.UsernameTaken:
                    message = Strings.UsernameTakenMessage;
                    break;
                case RegistrationStatus.EmailTaken:
                    message = Strings.EmailTakenMessage;
                    break;
                default:
                    message = Strings.UnexpectedErrorMessage;
                    break;
            }

            return message;
        }
    }
}
