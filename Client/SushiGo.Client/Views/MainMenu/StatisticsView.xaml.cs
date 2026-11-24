using log4net;
using SushiGo.Client.Properties;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;
using SushiGo.Client.Views.AccountSettings;
using System;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using SushiGo.Client.Assets;
using SushiGo.Client.Navigation;
using SushiGo.Client.Properties;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;

namespace SushiGo.Client.Views.MainMenu
{

    public partial class StatisticsView : UserControl
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(StatisticsView));

        public StatisticsView()
        {
            InitializeComponent();
            UsernameText.Text = SessionStore.Username;
            AvatarImage.Source = AvatarResources.GetAvatar(SessionStore.AvatarId);
        }

        private async void StatisticsView_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadStatisticsAsync();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ViewNavigator.Show(new MainMenuView());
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
                logger.Error("Could not load the statistics", fault);
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (CommunicationException ex)
            {
                logger.Error("Could not load the statistics", ex);
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
            catch (TimeoutException ex)
            {
                logger.Error("Could not load the statistics", ex);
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
    }
}
