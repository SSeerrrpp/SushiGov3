using System;
using System.ComponentModel;
using System.ServiceModel;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using log4net;
using SushiGo.Client.Properties;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;
using SushiGo.Client.Views.Shared;

namespace SushiGo.Client.Views.Profile
{
    public partial class ProfileSidePanelView : UserControl
    {
        private const int MinSearchQueryLength = 3;

        private const int MaxSearchQueryLength = 30;

        private const string SearchQueryPattern = @"^[A-Za-z0-9_]+$";

        private static readonly ILog logger = LogManager.GetLogger(typeof(ProfileSidePanelView));

        public ProfileSidePanelView()
        {
            InitializeComponent();

            if (!DesignerProperties.GetIsInDesignMode(this))
            {
                UsernameText.Text = SessionStore.Username;
                AvatarImage.Source = AvatarResources.GetAvatar(SessionStore.AvatarId);
                ShowFavoriteColor();
            }
        }

        private async void ProfileSidePanelView_Loaded(object sender, RoutedEventArgs e)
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

        private async void FriendsTabButton_Click(object sender, RoutedEventArgs e)
        {
            SearchInput.Clear();
            ShowSelectedTab();
            await LoadFriendsAsync();
        }

        private async void RequestsTabButton_Click(object sender, RoutedEventArgs e)
        {
            SearchInput.Clear();
            ShowSelectedTab();
            await LoadFriendRequestsAsync();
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
                ShowSelectedTab();
            }
        }

        private void ListedPlayerButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button playerButton && playerButton.DataContext is ListedPlayer player)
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
            ListedPlayer[] friends = await FetchPlayersAsync(
                client => client.GetFriendsAsync(SessionStore.SessionToken),
                FriendsMessage,
                "Could not load the friends list");

            if (friends != null)
            {
                ShowPlayers(FriendsItemsControl, FriendsMessage, friends, Strings.NoFriendsMessage);
            }
        }

        private async Task LoadFriendRequestsAsync()
        {
            ListedPlayer[] requests = await FetchPlayersAsync(
                client => client.GetFriendRequestsAsync(SessionStore.SessionToken),
                RequestsMessage,
                "Could not load the friend requests");

            if (requests != null)
            {
                ShowPlayers(RequestsItemsControl, RequestsMessage, requests, Strings.NoFriendRequestsMessage);
            }
        }

        private async Task<ListedPlayer[]> FetchPlayersAsync(
            Func<FriendshipServiceClient, Task<ListedPlayer[]>> request,
            TextBlock message,
            string failureLogMessage)
        {
            FriendshipServiceClient client = new FriendshipServiceClient();
            ListedPlayer[] players = null;

            try
            {
                players = await request(client);
            }
            catch (FaultException<ServiceFault> fault)
            {
                logger.Error(failureLogMessage, fault);
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (Exception ex) when (ex is CommunicationException || ex is TimeoutException)
            {
                logger.Error(failureLogMessage, ex);
                message.Text = Strings.ServerConnectionErrorMessage;
            }
            finally
            {
                ServiceClientCloser.Close(client);
            }

            return players;
        }

        private static void ShowPlayers(ItemsControl list, TextBlock message, ListedPlayer[] players, string emptyMessage)
        {
            list.ItemsSource = players;
            message.Text = players.Length == 0 ? emptyMessage : string.Empty;
        }

        private async Task SearchAsync(string username)
        {
            if (username.Length < MinSearchQueryLength)
            {
                ShowSearchResults(null, string.Format(Strings.SearchTooShortMessage, MinSearchQueryLength));
                return;
            }

            if (!IsValidSearchQuery(username))
            {
                ShowSearchResults(null, Strings.InvalidSearchMessage);
                return;
            }

            SearchInput.IsReadOnly = true;
            await SearchPlayersAsync(username);
            SearchInput.IsReadOnly = false;
        }

        private static bool IsValidSearchQuery(string username)
        {
            return username.Length <= MaxSearchQueryLength
                && Regex.IsMatch(username, SearchQueryPattern);
        }

        private async Task SearchPlayersAsync(string username)
        {
            FriendshipServiceClient client = new FriendshipServiceClient();

            try
            {
                ListedPlayer[] players = await client.SearchPlayersAsync(SessionStore.SessionToken, username);
                ShowFoundPlayers(players);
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

        private void ShowFoundPlayers(ListedPlayer[] players)
        {
            string message = players.Length == 0 ? Strings.NoPlayersFoundMessage : string.Empty;
            ShowSearchResults(players, message);
        }

        private void ShowSearchResults(ListedPlayer[] players, string message)
        {
            SearchResultsItemsControl.ItemsSource = players;
            SearchMessage.Text = message;
            ShowOnly(SearchResultsItemsControl, SearchMessage);
        }

        private void ShowSelectedTab()
        {
            SearchResultsItemsControl.ItemsSource = null;

            if (RequestsTabButton.IsChecked == true)
            {
                ShowOnly(RequestsItemsControl, RequestsMessage);
            }
            else
            {
                ShowOnly(FriendsItemsControl, FriendsMessage);
            }
        }

        private void ShowOnly(UIElement list, UIElement message)
        {
            UIElement[] areaElements =
            {
                FriendsItemsControl,
                FriendsMessage,
                RequestsItemsControl,
                RequestsMessage,
                SearchResultsItemsControl,
                SearchMessage
            };

            foreach (UIElement element in areaElements)
            {
                element.Visibility = Visibility.Collapsed;
            }

            list.Visibility = Visibility.Visible;
            message.Visibility = Visibility.Visible;
        }
    }
}
