using SushiGov3.Properties;
using SushiGov3.ServiceAccess;
using SushiGov3.SushiGoServer;
using System;
using System.ServiceModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace SushiGov3.Views
{
    public partial class ProfileSidePanel : UserControl
    {
        public ProfileSidePanel()
        {
            InitializeComponent();
            UsernameText.Text = SessionStore.Username;
        }

        private async void ProfileSidePanel_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadFriendsAsync();
        }

        private void StatisticsButton_Click(object sender, RoutedEventArgs e)
        {
            ViewNavigator.NavigateTo(new StatisticsView());
        }

        private void EditProfileButton_Click(object sender, RoutedEventArgs e)
        {
            ViewNavigator.NavigateTo(new AccountView());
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
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (CommunicationException)
            {
                FriendsMessage.Text = Strings.ServerConnectionErrorMessage;
            }
            catch (TimeoutException)
            {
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
    }
}
