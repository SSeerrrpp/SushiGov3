using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using log4net;
using SushiGo.Client.Properties;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;
using SushiGo.Client.Views.Shared;

namespace SushiGo.Client.Views.AccountSettings
{
    public partial class AvatarPickerView : UserControl
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(AvatarPickerView));

        private const byte FirstAvatarId = 1;

        private const byte AvatarCount = 25;

        public AvatarPickerView()
        {
            InitializeComponent();
            AvatarsListBox.ItemsSource = CreateAvatarIds();
        }

        public event EventHandler AvatarSaved;

        public event EventHandler Cancelled;

        public void Activate()
        {
            AvatarsListBox.SelectedItem = SessionStore.AvatarId;
            AvatarMessage.Text = string.Empty;
            SaveAvatarButton.IsDefault = true;
            CancelAvatarButton.IsCancel = true;
            AvatarsListBox.Focus();
        }

        public void Deactivate()
        {
            SaveAvatarButton.IsDefault = false;
            CancelAvatarButton.IsCancel = false;
        }

        private async void SaveAvatarButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(AvatarsListBox.SelectedItem is byte avatarId))
            {
                AvatarMessage.Text = Strings.InvalidAvatarMessage;
                return;
            }

            SetAvatarFormEnabled(false);
            await UpdateAvatarAsync(avatarId);
            SetAvatarFormEnabled(true);
        }

        private void CancelAvatarButton_Click(object sender, RoutedEventArgs e)
        {
            Cancelled?.Invoke(this, EventArgs.Empty);
        }

        private void SetAvatarFormEnabled(bool isEnabled)
        {
            AvatarsListBox.IsEnabled = isEnabled;
            SaveAvatarButton.IsEnabled = isEnabled;
            CancelAvatarButton.IsEnabled = isEnabled;
        }

        private async Task UpdateAvatarAsync(byte avatarId)
        {
            ProfileServiceClient client = new ProfileServiceClient();

            try
            {
                UpdateAvatarStatus status = await client.UpdateAvatarAsync(SessionStore.SessionToken, avatarId);
                ShowUpdateAvatarStatus(status, avatarId);
            }
            catch (FaultException<ServiceFault> fault)
            {
                logger.Error($"Could not update the avatar to {avatarId}", fault);
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (Exception ex) when (ex is CommunicationException || ex is TimeoutException)
            {
                logger.Error($"Could not update the avatar to {avatarId}", ex);
                AvatarMessage.Text = Strings.ServerConnectionErrorMessage;
            }
            finally
            {
                ServiceClientCloser.Close(client);
            }
        }

        private void ShowUpdateAvatarStatus(UpdateAvatarStatus status, byte avatarId)
        {
            if (status == UpdateAvatarStatus.InvalidAvatar)
            {
                AvatarMessage.Text = Strings.InvalidAvatarMessage;
                return;
            }

            SessionStore.UpdateAvatarId(avatarId);
            AvatarSaved?.Invoke(this, EventArgs.Empty);
        }

        private static List<byte> CreateAvatarIds()
        {
            List<byte> avatarIds = new List<byte>();

            for (int offset = 0; offset < AvatarCount; offset++)
            {
                avatarIds.Add((byte)(FirstAvatarId + offset));
            }

            return avatarIds;
        }
    }
}
