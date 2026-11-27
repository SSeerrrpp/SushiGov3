using System;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using log4net;
using SushiGo.Client.Properties;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;
using SushiGo.Client.Views.Shared;

namespace SushiGo.Client.Views.Room
{
    public partial class InviteFriendsView : UserControl
    {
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
