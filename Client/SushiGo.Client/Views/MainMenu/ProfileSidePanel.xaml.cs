using log4net;
using SushiGo.Client.Assets;
using SushiGo.Client.Navigation;
using SushiGo.Client.Properties;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;
using SushiGo.Client.Views.AccountSettings;
using System;
using System.ComponentModel;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace SushiGo.Client.Views.MainMenu
{
    public partial class ProfileSidePanel : UserControl
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(ProfileSidePanel));

        private const int MinSearchQueryLength = 3;

        public ProfileSidePanel()
        {
            InitializeComponent();

            if (!DesignerProperties.GetIsInDesignMode(this))
            {
                UsernameText.Text = SessionStore.Username;
                AvatarImage.Source = AvatarResources.GetAvatar(SessionStore.AvatarId);
                ShowFavoriteColor();
            }
        }

        private async void ProfileSidePanel_Loaded(object sender, RoutedEventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
            {
                return;
            }

            await LoadFriendsAsync();
        }

        private void StatisticsButton_Click(object sender, RoutedEventArgs e)
        {
            ViewNavigator.Show(new StatisticsView());
        }

        private void EditProfileButton_Click(object sender, RoutedEventArgs e)
        {
            ViewNavigator.Show(new AccountView());
        }

        private async void SearchInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (SearchInput.IsReadOnly)
            {
                return;
            }

            if (e.Key == Key.Escape)
            {
                SearchInput.Clear();
            }
            else if (e.Key == Key.Enter)
            {
                await SearchAsync(SearchInput.Text.Trim());
            }
        }

        private void SearchInput_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (SearchInput.Text.Length == 0)
            {
                ShowFriendsList();
            }
        }

        private void SearchResultButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button resultButton && resultButton.DataContext is FoundPlayer player)
            {
                ViewNavigator.Show(new AccountView(player.Username));
            }
        }

        private void ShowFavoriteColor()
        {
            if (SessionStore.FavoriteColor != null)
            {
                Color profileColor = (Color)ColorConverter.ConvertFromString(SessionStore.FavoriteColor);
                ProfileBorder.BorderBrush = new SolidColorBrush(profileColor);
            }
        }

        private async Task LoadFriendsAsync()
        {
            FriendshipServiceClient client = new FriendshipServiceClient();

            try
            {
                Friend[] friends = await client.GetFriendsAsync(SessionStore.SessionToken);
                ShowFriends(friends);
            }
            catch (FaultException<ServiceFault> fault)
            {
                logger.Error("Could not load the friends list", fault);
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (CommunicationException ex)
            {
                logger.Error("Could not load the friends list", ex);
                FriendsMessage.Text = Strings.ServerConnectionErrorMessage;
            }
            catch (TimeoutException ex)
            {
                logger.Error("Could not load the friends list", ex);
                FriendsMessage.Text = Strings.ServerConnectionErrorMessage;
            }
            finally
            {
                ServiceClientCloser.Close(client);
            }
        }

        private void ShowFriends(Friend[] friends)
        {
            FriendsItemsControl.ItemsSource = friends;
            FriendsMessage.Text = friends.Length == 0 ? Strings.NoFriendsMessage : string.Empty;
        }

        private async Task SearchAsync(string username)
        {
            if (username.Length < MinSearchQueryLength)
            {
                ShowSearchResults(null, string.Format(Strings.SearchTooShortMessage, MinSearchQueryLength));
                return;
            }

            SearchInput.IsReadOnly = true;
            await SearchPlayersAsync(username);
            SearchInput.IsReadOnly = false;
        }

        private async Task SearchPlayersAsync(string username)
        {
            FriendshipServiceClient client = new FriendshipServiceClient();

            try
            {
                SearchPlayersResult result = await client.SearchPlayersAsync(SessionStore.SessionToken, username);
                ShowSearchPlayersResult(result);
            }
            catch (FaultException<ServiceFault> fault)
            {
                logger.Error("Could not search players", fault);
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (Exception ex) when (ex is CommunicationException || ex is TimeoutException)
            {
                logger.Error("Could not search players", ex);
                ShowSearchResults(null, Strings.ServerConnectionErrorMessage);
            }
            finally
            {
                ServiceClientCloser.Close(client);
            }
        }

        private void ShowSearchPlayersResult(SearchPlayersResult result)
        {
            if (result.Status == SearchPlayersStatus.InvalidQuery)
            {
                ShowSearchResults(null, Strings.InvalidSearchMessage);
                return;
            }

            string message = result.Players.Length == 0 ? Strings.NoPlayersFoundMessage : string.Empty;
            ShowSearchResults(result.Players, message);
        }

        private void ShowSearchResults(FoundPlayer[] players, string message)
        {
            SearchResultsItemsControl.ItemsSource = players;
            SearchMessage.Text = message;
            FriendsItemsControl.Visibility = Visibility.Collapsed;
            FriendsMessage.Visibility = Visibility.Collapsed;
            SearchResultsItemsControl.Visibility = Visibility.Visible;
            SearchMessage.Visibility = Visibility.Visible;
        }

        private void ShowFriendsList()
        {
            SearchResultsItemsControl.ItemsSource = null;
            SearchResultsItemsControl.Visibility = Visibility.Collapsed;
            SearchMessage.Visibility = Visibility.Collapsed;
            FriendsItemsControl.Visibility = Visibility.Visible;
            FriendsMessage.Visibility = Visibility.Visible;
        }
    }
}
