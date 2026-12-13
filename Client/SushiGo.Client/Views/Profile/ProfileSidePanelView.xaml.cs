using System;
using System.Collections;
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

        private readonly NotificationWatcher notificationWatcher = new NotificationWatcher();

        public ProfileSidePanelView()
        {
            InitializeComponent();

            if (!DesignerProperties.GetIsInDesignMode(this))
            {
                UsernameText.Text = SessionStore.Username;
                AvatarImage.Source = AvatarResources.GetAvatar(SessionStore.AvatarId);
                ShowFavoriteColor();
                SocialPanel.Visibility = ToVisibility(!SessionStore.IsGuest);
                notificationWatcher.NotificationsChanged += OnNotificationsChanged;
            }
        }

        private async void ProfileSidePanelView_Loaded(object sender, RoutedEventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this) || SessionStore.IsGuest)
            {
                return;
            }

            await LoadFriendsAsync();
            notificationWatcher.Start();
            await notificationWatcher.RefreshAsync();
        }

        private void ProfileSidePanelView_Unloaded(object sender, RoutedEventArgs e)
        {
            notificationWatcher.Stop();
        }

        private async void ProfilePanel_MouseEnter(object sender, MouseEventArgs e)
        {
            if (!SessionStore.IsGuest)
            {
                if (FriendsTabButton.IsChecked == true)
                {
                    await LoadFriendsAsync();
                }

                await notificationWatcher.RefreshAsync();
            }
        }

        private void LeaderboardButton_Click(object sender, RoutedEventArgs e)
        {
            ViewNavigator.Show(new LeaderboardView());
        }

        private void EditProfileButton_Click(object sender, RoutedEventArgs e)
        {
            ViewNavigator.Show(new AccountView());
        }

        private async void ListTabButton_Click(object sender, RoutedEventArgs e)
        {
            SearchInput.Clear();
            ShowSelectedTab();

            if (FriendsTabButton.IsChecked == true)
            {
                await LoadFriendsAsync();
            }
            else
            {
                await notificationWatcher.RefreshAsync();
            }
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

        private void CopyRoomCodeButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button copyButton && copyButton.DataContext is RoomInvitation invitation
                && ClipboardCopier.TryCopy(invitation.RoomCode))
            {
                copyButton.Content = Strings.CopiedToolTip;
            }
        }

        private void OnNotificationsChanged(object sender, EventArgs e)
        {
            ShowPlayers(
                RequestsItemsControl,
                RequestsMessage,
                notificationWatcher.FriendRequests,
                Strings.NoFriendRequestsMessage);
            ShowPlayers(
                RoomInvitesItemsControl,
                RoomInvitesMessage,
                notificationWatcher.RoomInvitations,
                Strings.NoRoomInvitesMessage);
            RequestIndicator.Visibility = ToVisibility(notificationWatcher.HasFriendRequests);
            RoomInviteIndicator.Visibility = ToVisibility(notificationWatcher.HasRoomInvitations);
            NotificationIndicator.Visibility = ToVisibility(
                notificationWatcher.HasFriendRequests || notificationWatcher.HasRoomInvitations);
        }

        private static Visibility ToVisibility(bool isVisible)
        {
            return isVisible ? Visibility.Visible : Visibility.Collapsed;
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
                ListedPlayer[] friends = await client.GetFriendsAsync(SessionStore.SessionToken);
                ShowPlayers(FriendsItemsControl, FriendsMessage, friends, Strings.NoFriendsMessage);
            }
            catch (FaultException<ServiceFault> fault)
            {
                logger.Error("Could not load the friends list", fault);
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (Exception ex) when (ex is CommunicationException || ex is TimeoutException)
            {
                logger.Error("Could not load the friends list", ex);
                FriendsMessage.Text = Strings.ServerConnectionErrorMessage;
            }
            finally
            {
                ServiceClientCloser.Close(client);
            }
        }

        private static void ShowPlayers(ItemsControl list, TextBlock message, ICollection items, string emptyMessage)
        {
            list.ItemsSource = items;
            message.Text = items.Count == 0 ? emptyMessage : string.Empty;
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
            else if (RoomInvitesTabButton.IsChecked == true)
            {
                ShowOnly(RoomInvitesItemsControl, RoomInvitesMessage);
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
                RoomInvitesItemsControl,
                RoomInvitesMessage,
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
