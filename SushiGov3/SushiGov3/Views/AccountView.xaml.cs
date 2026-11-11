using System;
using System.IO;
using System.ServiceModel;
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
            ViewNavigator.NavigateTo(this, new MainMenuView());
        }

        private async void LogOutButton_Click(object sender, RoutedEventArgs e)
        {
            LogOutButton.IsEnabled = false;
            await LogOutAsync();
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
                ServiceErrorReporter.Report(this, fault.Detail.ErrorCode);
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
            EmailText.Text = account.Email;
            Root.Background = CreateBrush(account.FavoriteColor);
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
            ViewNavigator.NavigateTo(this, new LogInMenuView());
        }
    }
}
