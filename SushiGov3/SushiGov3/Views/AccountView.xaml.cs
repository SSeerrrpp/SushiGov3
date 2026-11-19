using System;
using System.IO;
using System.ServiceModel;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SushiGov3.Properties;
using SushiGov3.ServiceAccess;
using SushiGov3.SushiGoServer;

namespace SushiGov3.Views
{
    public partial class AccountView : UserControl
    {
        private const string FavoriteColorPattern = @"^#[0-9A-Fa-f]{6}$";

        private string favoriteColor;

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

        private void ChangeColorButton_Click(object sender, RoutedEventArgs e)
        {
            ShowFavoriteColorOverlay();
        }

        private void FavoriteColorInput_TextChanged(object sender, TextChangedEventArgs e)
        {
            string newColor = FavoriteColorInput.Text.Trim();

            FavoriteColorPreviewBar.Background = IsValidFavoriteColor(newColor)
                ? CreateBrush(newColor)
                : Brushes.Transparent;
        }

        private async void SaveColorButton_Click(object sender, RoutedEventArgs e)
        {
            string newColor = FavoriteColorInput.Text.Trim();

            if (!IsValidFavoriteColor(newColor))
            {
                FavoriteColorMessage.Text = Strings.InvalidColorMessage;
                return;
            }

            SetFavoriteColorFormEnabled(false);
            await UpdateFavoriteColorAsync(newColor.ToUpperInvariant());
            SetFavoriteColorFormEnabled(true);
        }

        private void CancelColorButton_Click(object sender, RoutedEventArgs e)
        {
            HideFavoriteColorOverlay();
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
            favoriteColor = account.FavoriteColor;
            UsernameText.Text = account.Username;
            EmailText.Text = account.Email;
            AccountCard.Background = CreateBrush(account.FavoriteColor);
            AvatarImage.Source = CreateAvatarImage(account.Avatar);
            WinsText.Text = account.Statistics.GamesWon.ToString();
            HighScoreText.Text = account.Statistics.HighestScore.ToString();
            TotalScoreText.Text = account.Statistics.TotalPoints.ToString();
            GamesPlayedText.Text = account.Statistics.GamesPlayed.ToString();
        }

        private static SolidColorBrush CreateBrush(string hexColorCode)
        {
            Color color = (Color)ColorConverter.ConvertFromString(hexColorCode);

            return new SolidColorBrush(color);
        }

        private static BitmapImage CreateAvatarImage(byte[] imageData)
        {
            BitmapImage image = null;

            if(imageData != null)
            {
                image = new BitmapImage();

                using(MemoryStream stream = new MemoryStream(imageData))
                {
                    image.BeginInit();
                    image.CacheOption = BitmapCacheOption.OnLoad;
                    image.StreamSource = stream;
                    image.EndInit();
                }
            }

            return image;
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

        private void ShowFavoriteColorOverlay()
        {
            FavoriteColorInput.Text = favoriteColor;
            FavoriteColorMessage.Text = string.Empty;
            SetAccountControlsEnabled(false);
            SaveColorButton.IsDefault = true;
            CancelColorButton.IsCancel = true;
            FavoriteColorOverlay.Visibility = Visibility.Visible;
            FavoriteColorInput.Focus();
            FavoriteColorInput.SelectAll();
        }

        private void HideFavoriteColorOverlay()
        {
            FavoriteColorOverlay.Visibility = Visibility.Collapsed;
            SaveColorButton.IsDefault = false;
            CancelColorButton.IsCancel = false;
            SetAccountControlsEnabled(true);
        }

        private void SetAccountControlsEnabled(bool isEnabled)
        {
            BackButton.IsEnabled = isEnabled;
            ChangeAvatarButton.IsEnabled = isEnabled;
            ChangePasswordButton.IsEnabled = isEnabled;
            ChangeColorButton.IsEnabled = isEnabled;
            LogOutButton.IsEnabled = isEnabled;
        }

        private static bool IsValidFavoriteColor(string color)
        {
            return Regex.IsMatch(color, FavoriteColorPattern);
        }

        private void SetFavoriteColorFormEnabled(bool isEnabled)
        {
            FavoriteColorInput.IsEnabled = isEnabled;
            SaveColorButton.IsEnabled = isEnabled;
            CancelColorButton.IsEnabled = isEnabled;
        }

        private async Task UpdateFavoriteColorAsync(string newColor)
        {
            ProfileServiceClient client = new ProfileServiceClient();

            try
            {
                UpdateFavoriteColorStatus status =
                    await client.UpdateFavoriteColorAsync(SessionStore.SessionToken, newColor);
                ShowUpdateFavoriteColorStatus(status, newColor);
            }
            catch (FaultException<ServiceFault> fault)
            {
                // TODO: Log this error with log4net (Phase A4).
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (Exception ex) when (ex is CommunicationException || ex is TimeoutException)
            {
                // TODO: Log this error with log4net (Phase A4).
                FavoriteColorMessage.Text = Strings.ServerConnectionErrorMessage;
            }
            finally
            {
                ServiceClientCloser.Close(client);
            }
        }

        private void ShowUpdateFavoriteColorStatus(UpdateFavoriteColorStatus status, string newColor)
        {
            if (status == UpdateFavoriteColorStatus.InvalidColor)
            {
                FavoriteColorMessage.Text = Strings.InvalidColorMessage;
                return;
            }

            favoriteColor = newColor;
            AccountCard.Background = CreateBrush(newColor);
            HideFavoriteColorOverlay();
        }
    }
}
