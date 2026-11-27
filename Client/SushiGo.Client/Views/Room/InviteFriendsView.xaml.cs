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
using SushiGo.Client.Views.Shared;

namespace SushiGo.Client.Views.Room
{
    public partial class InviteFriendsView : UserControl
    {
        private const string InvitedButtonBrushKey = "InactiveButtonBrush";

        private static readonly ILog logger = LogManager.GetLogger(typeof(InviteFriendsView));

        public InviteFriendsView()
        {
            InitializeComponent();
        }

        public event EventHandler Closed;

        public async Task ActivateAsync()
        {
            CloseButton.IsCancel = true;
            CloseButton.Focus();
            FriendsItemsControl.ItemsSource = null;
            FriendsMessage.Text = string.Empty;
            InviteMessage.Text = string.Empty;
            await LoadFriendsAsync();
        }

        public void Deactivate()
        {
            CloseButton.IsCancel = false;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Closed?.Invoke(this, EventArgs.Empty);
        }

        private async void InviteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button inviteButton && inviteButton.Tag is string username)
            {
                inviteButton.IsEnabled = false;
                await InviteAsync(inviteButton, username);
            }
        }

        private async Task InviteAsync(Button inviteButton, string username)
        {
            RoomServiceClient client = RoomConnectionStore.Client;

            try
            {
                InviteToRoomStatus status = client == null
                    ? InviteToRoomStatus.NotInRoom
                    : await client.InviteToRoomAsync(username);
                ShowInviteResult(inviteButton, username, status);
            }
            catch (FaultException<ServiceFault> fault)
            {
                logger.Error("Could not invite a friend to the room", fault);
                inviteButton.IsEnabled = true;
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (Exception ex) when (ex is CommunicationException || ex is TimeoutException)
            {
                logger.Error("Could not invite a friend to the room", ex);
                inviteButton.IsEnabled = true;
                InviteMessage.Text = Strings.ServerConnectionErrorMessage;
            }
        }

        private void ShowInviteResult(Button inviteButton, string username, InviteToRoomStatus status)
        {
            if (status == InviteToRoomStatus.Sent || status == InviteToRoomStatus.AlreadyInvited)
            {
                inviteButton.Content = Strings.InvitedButtonText;
                inviteButton.Background = (Brush)FindResource(InvitedButtonBrushKey);
                InviteMessage.Text = string.Empty;
                return;
            }

            inviteButton.IsEnabled = true;
            InviteMessage.Text = GetInviteErrorMessage(status, username);
        }

        private static string GetInviteErrorMessage(InviteToRoomStatus status, string username)
        {
            switch (status)
            {
                case InviteToRoomStatus.NotFriends:
                    return Strings.InviteNotFriendsMessage;
                case InviteToRoomStatus.AlreadyInRoom:
                    return string.Format(Strings.InviteAlreadyInRoomMessage, username);
                case InviteToRoomStatus.RoomUnavailable:
                    return Strings.InviteRoomUnavailableMessage;
                case InviteToRoomStatus.PlayerNotFound:
                    return Strings.PlayerNotFoundMessage;
                default:
                    return Strings.UnexpectedErrorMessage;
            }
        }

        private async Task LoadFriendsAsync()
        {
            FriendshipServiceClient client = new FriendshipServiceClient();

            try
            {
                ListedPlayer[] friends = await client.GetFriendsAsync(SessionStore.SessionToken);
                FriendsItemsControl.ItemsSource = friends;
                FriendsMessage.Text = friends.Length == 0 ? Strings.NoFriendsMessage : string.Empty;
            }
            catch (FaultException<ServiceFault> fault)
            {
                logger.Error("Could not load the friends to invite", fault);
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (Exception ex) when (ex is CommunicationException || ex is TimeoutException)
            {
                logger.Error("Could not load the friends to invite", ex);
                FriendsMessage.Text = Strings.ServerConnectionErrorMessage;
            }
            finally
            {
                ServiceClientCloser.Close(client);
            }
        }
    }
}
