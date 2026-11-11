using System;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using SushiGov3.ServiceAccess;
using SushiGov3.SushiGoServer;

namespace SushiGov3.Debugging
{
    public partial class DebugWindow : Window
    {
        private const string ServerUnavailableText = "Could not reach the server.";
        private const string ServerErrorText = "The server could not complete the request.";
        private const string AccountCountFormat = "{0} account(s)";

        public DebugWindow()
        {
            InitializeComponent();
        }

        private async void DebugWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadAccountsAsync();
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadAccountsAsync();
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button deleteButton && deleteButton.Tag is int accountId)
            {
                deleteButton.IsEnabled = false;

                if (await TryDeleteAccountAsync(accountId))
                {
                    await LoadAccountsAsync();
                }
                else
                {
                    deleteButton.IsEnabled = true;
                }
            }
        }

        private async Task LoadAccountsAsync()
        {
            AccountMaintenanceServiceClient client = new AccountMaintenanceServiceClient();

            try
            {
                RegisteredAccount[] accounts = await client.GetRegisteredAccountsAsync();
                AccountsItemsControl.ItemsSource = accounts;
                StatusText.Text = string.Format(AccountCountFormat, accounts.Length);
            }
            catch (FaultException)
            {
                StatusText.Text = ServerErrorText;
            }
            catch (CommunicationException)
            {
                StatusText.Text = ServerUnavailableText;
            }
            catch (TimeoutException)
            {
                StatusText.Text = ServerUnavailableText;
            }
            finally
            {
                ServiceClientCloser.Close(client);
            }
        }

        private async Task<bool> TryDeleteAccountAsync(int accountId)
        {
            AccountMaintenanceServiceClient client = new AccountMaintenanceServiceClient();

            try
            {
                await client.DeleteAccountAsync(accountId);
                return true;
            }
            catch (FaultException)
            {
                StatusText.Text = ServerErrorText;
            }
            catch (CommunicationException)
            {
                StatusText.Text = ServerUnavailableText;
            }
            catch (TimeoutException)
            {
                StatusText.Text = ServerUnavailableText;
            }
            finally
            {
                ServiceClientCloser.Close(client);
            }

            return false;
        }
    }
}
