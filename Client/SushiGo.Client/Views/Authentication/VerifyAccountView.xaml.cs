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
using SushiGo.Client.Views.Shared;

namespace SushiGo.Client.Views.Authentication
{
    public partial class VerifyAccountView : UserControl
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(VerifyAccountView));

        private readonly string identifier;

        public VerifyAccountView(string identifier)
        {
            InitializeComponent();
            this.identifier = identifier;
        }

        private void VerifyAccountView_Loaded(object sender, RoutedEventArgs e)
        {
            CodeInput.Focus();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ViewNavigator.Show(new LogInMenuView());
        }

        private void LanguageButton_Click(object sender, RoutedEventArgs e)
        {
            LanguageManager.ToggleLanguage();
            ViewNavigator.Show(new VerifyAccountView(identifier));
        }

        private async void VerifyButton_Click(object sender, RoutedEventArgs e)
        {
            string code = CodeInput.Text.Trim();

            if (string.IsNullOrEmpty(code))
            {
                StatusMessage.Content = Strings.EmptyFieldsMessage;
            }
            else
            {
                StatusMessage.Content = string.Empty;
                VerifyButton.IsEnabled = false;
                await VerifyAsync(code);
                VerifyButton.IsEnabled = true;
            }
        }

        private async void ResendCodeButton_Click(object sender, RoutedEventArgs e)
        {
            StatusMessage.Content = string.Empty;
            ResendCodeButton.IsEnabled = false;
            await ResendCodeAsync();
            ResendCodeButton.IsEnabled = true;
        }

        private async Task VerifyAsync(string code)
        {
            AccountServiceClient client = new AccountServiceClient();

            try
            {
                VerificationStatus status = await client.VerifyAccountAsync(identifier, code);
                ShowVerificationResult(status);
            }
            catch (FaultException<ServiceFault> fault)
            {
                logger.Error("Could not verify the account", fault);
                StatusMessage.Content = Strings.ServerConnectionErrorMessage;
            }
            catch (CommunicationException ex)
            {
                logger.Error("Could not verify the account", ex);
                StatusMessage.Content = Strings.ServerConnectionErrorMessage;
            }
            catch (TimeoutException ex)
            {
                logger.Error("Could not verify the account", ex);
                StatusMessage.Content = Strings.ServerConnectionErrorMessage;
            }
            finally
            {
                ServiceClientCloser.Close(client);
            }
        }

        private async Task ResendCodeAsync()
        {
            AccountServiceClient client = new AccountServiceClient();

            try
            {
                ResendVerificationCodeStatus status = await client.ResendVerificationCodeAsync(identifier);
                StatusMessage.Content = GetResendMessage(status);
            }
            catch (FaultException<ServiceFault> fault)
            {
                logger.Error("Could not resend the verification code", fault);
                StatusMessage.Content = Strings.ServerConnectionErrorMessage;
            }
            catch (CommunicationException ex)
            {
                logger.Error("Could not resend the verification code", ex);
                StatusMessage.Content = Strings.ServerConnectionErrorMessage;
            }
            catch (TimeoutException ex)
            {
                logger.Error("Could not resend the verification code", ex);
                StatusMessage.Content = Strings.ServerConnectionErrorMessage;
            }
            finally
            {
                ServiceClientCloser.Close(client);
            }
        }

        private void ShowVerificationResult(VerificationStatus status)
        {
            if (status == VerificationStatus.Success)
            {
                MessageBox.Show(Strings.AccountVerifiedMessage);
                ViewNavigator.Show(new LogInMenuView());
            }
            else
            {
                StatusMessage.Content = GetVerificationErrorMessage(status);
            }
        }

        private static string GetResendMessage(ResendVerificationCodeStatus status)
        {
            switch (status)
            {
                case ResendVerificationCodeStatus.Sent:
                    return Strings.CodeResentMessage;
                case ResendVerificationCodeStatus.TooSoon:
                    return Strings.ResendTooSoonMessage;
                default:
                    return Strings.VerificationEmailFailedMessage;
            }
        }

        private static string GetVerificationErrorMessage(VerificationStatus status)
        {
            string message;
            switch (status)
            {
                case VerificationStatus.InvalidCode:
                    message = Strings.InvalidCodeMessage;
                    break;
                case VerificationStatus.CodeExpired:
                    message = Strings.CodeExpiredMessage;
                    break;
                case VerificationStatus.TooManyAttempts:
                    message = Strings.TooManyAttemptsMessage;
                    break;
                default:
                    message = Strings.UnexpectedErrorMessage;
                    break;
            }

            return message;
        }
    }
}
