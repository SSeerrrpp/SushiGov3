using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Windows.Threading;
using log4net;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;
using SushiGo.Client.Views.Shared;

namespace SushiGo.Client.Views.Profile
{
    public class NotificationWatcher
    {
        private const int PollIntervalSeconds = 15;
        private const int ExpiryCheckIntervalSeconds = 1;

        private static readonly ILog logger = LogManager.GetLogger(typeof(NotificationWatcher));

        private readonly DispatcherTimer pollTimer;
        private readonly DispatcherTimer expiryTimer;
        private readonly List<(RoomInvitation Invitation, DateTime ExpiresAt)> invitations =
            new List<(RoomInvitation Invitation, DateTime ExpiresAt)>();

        private bool isRefreshing;

        public NotificationWatcher()
        {
            pollTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(PollIntervalSeconds) };
            pollTimer.Tick += OnPollTimerTick;
            expiryTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(ExpiryCheckIntervalSeconds) };
            expiryTimer.Tick += OnExpiryTimerTick;
        }

        public event EventHandler NotificationsChanged;

        public ListedPlayer[] FriendRequests { get; private set; } = new ListedPlayer[0];

        public RoomInvitation[] RoomInvitations => invitations.Select(entry => entry.Invitation).ToArray();

        public bool HasFriendRequests => FriendRequests.Length > 0;

        public bool HasRoomInvitations => invitations.Count > 0;

        public void Start()
        {
            pollTimer.Start();
            expiryTimer.Start();
        }

        public void Stop()
        {
            pollTimer.Stop();
            expiryTimer.Stop();
        }

        public async Task RefreshAsync()
        {
            if (isRefreshing)
            {
                return;
            }

            isRefreshing = true;
            ProfileServiceClient client = new ProfileServiceClient();

            try
            {
                ShowNotifications(await client.GetNotificationsAsync(SessionStore.SessionToken));
            }
            catch (FaultException<ServiceFault> fault)
            {
                logger.Error("Could not load the notifications", fault);
                Stop();
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (Exception ex) when (ex is CommunicationException || ex is TimeoutException)
            {
                logger.Warn("Could not load the notifications", ex);
            }
            finally
            {
                ServiceClientCloser.Close(client);
                isRefreshing = false;
            }
        }

        private async void OnPollTimerTick(object sender, EventArgs e)
        {
            await RefreshAsync();
        }

        private void OnExpiryTimerTick(object sender, EventArgs e)
        {
            if (invitations.RemoveAll(entry => entry.ExpiresAt <= DateTime.UtcNow) > 0)
            {
                NotificationsChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private void ShowNotifications(PlayerNotifications notifications)
        {
            DateTime now = DateTime.UtcNow;
            FriendRequests = notifications.FriendRequests;
            invitations.Clear();
            invitations.AddRange(notifications.RoomInvitations
                .Select(invitation => (invitation, now.AddSeconds(invitation.SecondsLeft))));
            NotificationsChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
