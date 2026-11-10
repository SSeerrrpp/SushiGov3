using System;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using SushiGov3.Properties;
using SushiGov3.ServiceAccess;
using SushiGov3.SushiGoServer;

namespace SushiGov3.Views
{

    public partial class StatisticsView : UserControl
    {
        public StatisticsView()
        {
            InitializeComponent();
            UsernameText.Text = SessionStore.Username;
        }

        private async void StatisticsView_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadStatisticsAsync();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ShowView(new MainMenuView());
        }

        private async Task LoadStatisticsAsync()
        {
            ProfileServiceClient client = new ProfileServiceClient();

            try
            {
                ProfileStats statistics = await client.GetStatisticsAsync(SessionStore.SessionToken);
                ShowStatistics(statistics);
            }
            catch (FaultException<ServiceFault> fault)
            {
                ShowServiceError(fault.Detail.ErrorCode);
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

        private void ShowStatistics(ProfileStats statistics)
        {
            WinsText.Text = statistics.GamesWon.ToString();
            HighScoreText.Text = statistics.HighestScore.ToString();
            TotalScoreText.Text = statistics.TotalPoints.ToString();
            GamesPlayedText.Text = statistics.GamesPlayed.ToString();
        }

        private void ShowServiceError(ServiceErrorCode errorCode)
        {
            if (errorCode == ServiceErrorCode.SessionExpired)
            {
                MessageBox.Show(Strings.SessionExpiredMessage);
                ShowView(new LogInMenuView());
            }
            else
            {
                MessageBox.Show(Strings.UnexpectedErrorMessage);
            }
        }

        private void ShowView(UserControl nextView)
        {
            if (Window.GetWindow(this) is MainWindow mainWindow)
            {
                mainWindow.NavigateTo(nextView);
            }
        }
    }
}
