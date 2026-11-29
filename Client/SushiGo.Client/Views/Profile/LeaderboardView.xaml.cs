using System;
using System.Linq;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using log4net;
using SushiGo.Client.Properties;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;
using SushiGo.Client.Views.MainMenu;
using SushiGo.Client.Views.Shared;

namespace SushiGo.Client.Views.Profile
{

    public partial class LeaderboardView : UserControl
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(LeaderboardView));
        public LeaderboardView()
        {
            InitializeComponent();
        }

        private async void LeaderboardView_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadLeaderboardAsync(LeaderboardCategory.GamesWon);
        }

        private async void CategoryTabButton_Click(object sender, RoutedEventArgs e)
        {
            RadioButton tabButton = (RadioButton)sender;
            await LoadLeaderboardAsync((LeaderboardCategory)tabButton.Tag);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ViewNavigator.Show(new MainMenuView());
        }

        private async Task LoadLeaderboardAsync(LeaderboardCategory category)
        {
            ProfileServiceClient client = new ProfileServiceClient();

            try
            {
                LeaderboardEntry[] entries = await client.GetLeaderboardAsync(SessionStore.SessionToken, category);
                ShowLeaderboard(entries);
            }
            catch (FaultException<ServiceFault> fault)
            {
                logger.Error("Could not load the leaderboard", fault);
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (CommunicationException ex)
            {
                logger.Error("Could not load the leaderboard", ex);
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
            catch (TimeoutException ex)
            {
                logger.Error("Could not load the leaderboard", ex);
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
            finally
            {
                ServiceClientCloser.Close(client);
            }
        }

        private void ShowLeaderboard(LeaderboardEntry[] entries)
        {
            LeaderboardItemsControl.ItemsSource = entries.Take(entries.Length - 1).ToList();
            PlayerEntryControl.Content = entries.Last();
        }
    }
}
