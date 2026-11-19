using System;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SushiGov3.Properties;
using SushiGov3.ServiceAccess;
using SushiGov3.SushiGoServer;

namespace SushiGov3.Views
{
    public partial class AccountView : UserControl
    {
        public AccountView()
        {
            InitializeComponent();
        }

        private async void AccountView_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadAccountAsync();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ViewNavigator.NavigateTo(new MainMenuView());
        }

        private async void LogOutButton_Click(object sender, RoutedEventArgs e)
        {
            LogOutButton.IsEnabled = false;
            await LogOutAsync();
        }

        private void EditProfileButton_Click(object sender, RoutedEventArgs e)
        {
            ShowAccountSettingsOverlay();
        }

        private void AccountSettingsView_AvatarChanged(object sender, EventArgs e)
        {
            AvatarImage.Source = AvatarResources.GetAvatar(SessionStore.AvatarId);
        }

        private void AccountSettingsView_FavoriteColorChanged(object sender, EventArgs e)
        {
            AccountCard.BorderBrush = CreateBrush(SessionStore.FavoriteColor);
        }

        private void AccountSettingsView_Closed(object sender, EventArgs e)
        {
            HideAccountSettingsOverlay();
        }

        private async Task LoadAccountAsync()
        {
            AccountServiceClient client = new AccountServiceClient();

            try
            {
                PlayerAccount account = await client.GetAccountAsync(SessionStore.SessionToken);
                ShowAccount(account);
            }
            catch (FaultException<ServiceFault> fault)
            {
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (CommunicationException)
            {
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
            catch (TimeoutException)
            {
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
            finally
            {
                ServiceClientCloser.Close(client);
            }
        }

        private void ShowAccount(PlayerAccount account)
        {
            UsernameText.Text = account.Username;
            EmailText.Text = string.Format(Strings.OwnEmailText, account.Email);
            AccountCard.BorderBrush = CreateBrush(account.FavoriteColor);
            AvatarImage.Source = AvatarResources.GetAvatar(account.AvatarId);
            GamesPlayedText.Text = account.Statistics.GamesPlayed.ToString();
            WinsText.Text = account.Statistics.GamesWon.ToString();
            HighScoreText.Text = account.Statistics.HighestScore.ToString();
            TotalScoreText.Text = account.Statistics.TotalPoints.ToString();
        }

        private static SolidColorBrush CreateBrush(string hexColorCode)
        {
            Color color = (Color)ColorConverter.ConvertFromString(hexColorCode);

            return new SolidColorBrush(color);
        }

        private async Task LogOutAsync()
        {
            AccountServiceClient client = new AccountServiceClient();

            try
            {
                await client.LogOutAsync(SessionStore.SessionToken);
            }
            catch (CommunicationException)
            {
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
            catch (TimeoutException)
            {
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
            finally
            {
                ServiceClientCloser.Close(client);
            }

            SessionStore.Clear();
            ViewNavigator.NavigateTo(new LogInMenuView());
        }

        private void ShowAccountSettingsOverlay()
        {
            SetAccountControlsEnabled(false);
            BackButton.IsCancel = false;
            AccountSettingsOverlay.Visibility = Visibility.Visible;
            AccountSettingsView.ShowMenu();
        }

        private void HideAccountSettingsOverlay()
        {
            AccountSettingsOverlay.Visibility = Visibility.Collapsed;
            BackButton.IsCancel = true;
            SetAccountControlsEnabled(true);
            EditProfileButton.Focus();
        }

        private void SetAccountControlsEnabled(bool isEnabled)
        {
            BackButton.IsEnabled = isEnabled;
            EditProfileButton.IsEnabled = isEnabled;
            LogOutButton.IsEnabled = isEnabled;
        }
    }
}
