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

namespace SushiGo.Client.Views.Profile
{
    public partial class FriendshipActionsView : UserControl
    {
        private const string PrimaryButtonBrushKey = "PrimaryButtonBrush";
        private const string InactiveButtonBrushKey = "InactiveButtonBrush";
        private const string RemoveButtonBrushKey = "BrandRedBrush";

        private static readonly ILog logger = LogManager.GetLogger(typeof(FriendshipActionsView));

        private string username;

        private PlayerFriendshipStatus friendshipStatus;

        public FriendshipActionsView()
        {
            InitializeComponent();
        }

        public void Show(string username, PlayerFriendshipStatus friendshipStatus)
        {
            this.username = username;
            this.friendshipStatus = friendshipStatus;
            ShowFriendshipStatus();
        }

        private async void FriendButton_Click(object sender, RoutedEventArgs e)
        {
            if (friendshipStatus != PlayerFriendshipStatus.Friends)
            {
                await UpdateFriendshipAsync(SendFriendRequestAsync);
            }
            else if (IsRemovalConfirmed())
            {
                await UpdateFriendshipAsync(RemoveFriendAsync);
            }
        }

        private async void DeclineFriendRequestButton_Click(object sender, RoutedEventArgs e)
        {
            await UpdateFriendshipAsync(DeclineFriendRequestAsync);
        }

        private bool IsRemovalConfirmed()
        {
            MessageBoxResult answer = MessageBox.Show(
                string.Format(Strings.RemoveFriendConfirmationMessage, username),
                Strings.RemoveFriendButtonText,
                MessageBoxButton.YesNo);

            return answer == MessageBoxResult.Yes;
        }

        private async Task<PlayerFriendshipStatus> SendFriendRequestAsync(FriendshipServiceClient client)
        {
            SendFriendRequestStatus status = await client.SendFriendRequestAsync(SessionStore.SessionToken, username);

            switch (status)
            {
                case SendFriendRequestStatus.Sent:
                case SendFriendRequestStatus.AlreadySent:
                    return PlayerFriendshipStatus.RequestSent;
                case SendFriendRequestStatus.Accepted:
                case SendFriendRequestStatus.AlreadyFriends:
                    return PlayerFriendshipStatus.Friends;
                default:
                    MessageBox.Show(Strings.PlayerNotFoundMessage);
                    return PlayerFriendshipStatus.None;
            }
        }

        private async Task<PlayerFriendshipStatus> RemoveFriendAsync(FriendshipServiceClient client)
        {
            await client.RemoveFriendAsync(SessionStore.SessionToken, username);
            return PlayerFriendshipStatus.None;
        }

        private async Task<PlayerFriendshipStatus> DeclineFriendRequestAsync(FriendshipServiceClient client)
        {
            await client.DeclineFriendRequestAsync(SessionStore.SessionToken, username);
            return PlayerFriendshipStatus.None;
        }

        private async Task UpdateFriendshipAsync(Func<FriendshipServiceClient, Task<PlayerFriendshipStatus>> request)
        {
            FriendButton.IsEnabled = false;
            DeclineFriendRequestButton.IsEnabled = false;
            FriendshipServiceClient client = new FriendshipServiceClient();

            try
            {
                friendshipStatus = await request(client);
            }
            catch (FaultException<ServiceFault> fault)
            {
                logger.Error("Could not update a friendship", fault);
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (Exception ex) when (ex is CommunicationException || ex is TimeoutException)
            {
                logger.Error("Could not update a friendship", ex);
                MessageBox.Show(Strings.ServerConnectionErrorMessage);
            }
            finally
            {
                ServiceClientCloser.Close(client);
                ShowFriendshipStatus();
            }
        }

        private void ShowFriendshipStatus()
        {
            FriendButton.Content = GetFriendButtonText(friendshipStatus);
            FriendButton.Background = (Brush)FindResource(GetFriendButtonBrushKey(friendshipStatus));
            FriendButton.IsEnabled = friendshipStatus != PlayerFriendshipStatus.RequestSent;
            DeclineFriendRequestButton.IsEnabled = true;
            DeclineFriendRequestButton.Visibility = friendshipStatus == PlayerFriendshipStatus.RequestReceived
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private static string GetFriendButtonBrushKey(PlayerFriendshipStatus status)
        {
            switch (status)
            {
                case PlayerFriendshipStatus.RequestSent:
                    return InactiveButtonBrushKey;
                case PlayerFriendshipStatus.Friends:
                    return RemoveButtonBrushKey;
                default:
                    return PrimaryButtonBrushKey;
            }
        }

        private static string GetFriendButtonText(PlayerFriendshipStatus status)
        {
            switch (status)
            {
                case PlayerFriendshipStatus.RequestSent:
                    return Strings.FriendRequestSentText;
                case PlayerFriendshipStatus.RequestReceived:
                    return Strings.AcceptFriendRequestButtonText;
                case PlayerFriendshipStatus.Friends:
                    return Strings.RemoveFriendButtonText;
                default:
                    return Strings.AddFriendButtonText;
            }
        }
    }
}
