using System;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using log4net;
using SushiGo.Client.Properties;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;
using SushiGo.Client.Views.Authentication;
using SushiGo.Client.Views.MainMenu;
using SushiGo.Client.Views.Shared;

namespace SushiGo.Client.Views.Profile
{
    public partial class AccountView : UserControl
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(AccountView));

        private readonly string username;

        private readonly bool isOwner;

        public AccountView()
            : this(SessionStore.Username)
        {
        }

        public AccountView(string username)
        {
            InitializeComponent();
            this.username = username;
            isOwner = string.Equals(username, SessionStore.Username, StringComparison.OrdinalIgnoreCase);
            ShowOwnerControls();
        }

        private async void AccountView_Loaded(object sender, RoutedEventArgs e)
        {
            if (isOwner)
            {
                await LoadAccountAsync();
            }
            else
            {
                await LoadPlayerProfileAsync();
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ViewNavigator.Show(new MainMenuView());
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

        private void ShowOwnerControls()
        {
            Visibility ownerVisibility = isOwner ? Visibility.Visible : Visibility.Collapsed;
            EmailText.Visibility = ownerVisibility;
            EmailPrivacyText.Visibility = ownerVisibility;
            EditProfileButton.Visibility = ownerVisibility;
            LogOutButton.Visibility = ownerVisibility;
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
                logger.Error("Could not load the account", fault);
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (CommunicationException ex)
            {
                logger.Error("Could not load the account", ex);
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
            catch (TimeoutException ex)
            {
                logger.Error("Could not load the account", ex);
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
            EmailText.Text = account.Email;
            AccountCard.BorderBrush = CreateBrush(account.FavoriteColor);
            AvatarImage.Source = AvatarResources.GetAvatar(account.AvatarId);
            ShowStatistics(account.Statistics);
        }

        private void ShowStatistics(ProfileStats statistics)
        {
            GamesPlayedText.Text = statistics.GamesPlayed.ToString();
            WinsText.Text = statistics.GamesWon.ToString();
            HighScoreText.Text = statistics.HighestScore.ToString();
            TotalScoreText.Text = statistics.TotalPoints.ToString();
        }

        private async Task LoadPlayerProfileAsync()
        {
            ProfileServiceClient client = new ProfileServiceClient();

            try
            {
                PlayerProfile profile = await client.GetPlayerProfileAsync(SessionStore.SessionToken, username);
                ShowPlayerProfile(profile);
            }
            catch (FaultException<ServiceFault> fault)
            {
                logger.Error("Could not load a player profile", fault);
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (Exception ex) when (ex is CommunicationException || ex is TimeoutException)
            {
                logger.Error("Could not load a player profile", ex);
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
            finally
            {
                ServiceClientCloser.Close(client);
            }
        }

        private void ShowPlayerProfile(PlayerProfile profile)
        {
            if (profile == null)
            {
                MessageBox.Show(Strings.PlayerNotFoundMessage);
                ViewNavigator.Show(new MainMenuView());
                return;
            }

            UsernameText.Text = profile.Username;
            AccountCard.BorderBrush = CreateBrush(profile.FavoriteColor);
            AvatarImage.Source = AvatarResources.GetAvatar(profile.AvatarId);
            ShowStatistics(profile.Statistics);
            FriendshipActions.Show(profile.Username, profile.FriendshipStatus);
            FriendshipActions.Visibility = Visibility.Visible;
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
            catch (CommunicationException ex)
            {
                logger.Error("Could not log out", ex);
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
            catch (TimeoutException ex)
            {
                logger.Error("Could not log out", ex);
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
            finally
            {
                ServiceClientCloser.Close(client);
            }

            SessionStore.Clear();
            ViewNavigator.Show(new LogInMenuView());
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
