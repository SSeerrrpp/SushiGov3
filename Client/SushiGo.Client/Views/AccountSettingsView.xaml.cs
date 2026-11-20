using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SushiGo.Client.Properties;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;

namespace SushiGo.Client.Views
{
    public partial class AccountSettingsView : UserControl
    {
        private const string FavoriteColorPattern = @"^#[0-9A-Fa-f]{6}$";

        private const byte FirstAvatarId = 1;

        private const byte AvatarCount = 25;

        public AccountSettingsView()
        {
            InitializeComponent();
            AvatarsListBox.ItemsSource = CreateAvatarIds();
        }

        public event EventHandler AvatarChanged;

        public event EventHandler FavoriteColorChanged;

        public event EventHandler Closed;

        private void ChangeAvatarButton_Click(object sender, RoutedEventArgs e)
        {
            ShowAvatarPicker();
        }

        private void ChangeColorButton_Click(object sender, RoutedEventArgs e)
        {
            ShowFavoriteColorForm();
        }

        private void CloseSettingsButton_Click(object sender, RoutedEventArgs e)
        {
            Closed?.Invoke(this, EventArgs.Empty);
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
            ShowMenu();
        }

        private void FavoriteColorInput_TextChanged(object sender, TextChangedEventArgs e)
        {
            string newColor = FavoriteColorInput.Text.Trim();

            FavoriteColorPreviewBar.Background = IsValidFavoriteColor(newColor)
                ? CreateBrush(newColor)
                : Brushes.Transparent;
        }

        private async void SaveColorButton_Click(object sender, RoutedEventArgs e)
        {
            string newColor = FavoriteColorInput.Text.Trim();

            if (!IsValidFavoriteColor(newColor))
            {
                FavoriteColorMessage.Text = Strings.InvalidColorMessage;
                return;
            }

            SetFavoriteColorFormEnabled(false);
            await UpdateFavoriteColorAsync(newColor.ToUpperInvariant());
            SetFavoriteColorFormEnabled(true);
        }

        private void CancelColorButton_Click(object sender, RoutedEventArgs e)
        {
            ShowMenu();
        }

        public void ShowMenu()
        {
            ShowPanel(SettingsMenuPanel);
            CloseSettingsButton.IsCancel = true;
            ChangeAvatarButton.Focus();
        }

        private void ShowAvatarPicker()
        {
            AvatarsListBox.SelectedItem = SessionStore.AvatarId;
            AvatarMessage.Text = string.Empty;
            ShowPanel(AvatarPickerPanel);
            SaveAvatarButton.IsDefault = true;
            CancelAvatarButton.IsCancel = true;
            AvatarsListBox.Focus();
        }

        private void ShowFavoriteColorForm()
        {
            FavoriteColorInput.Text = SessionStore.FavoriteColor;
            FavoriteColorMessage.Text = string.Empty;
            ShowPanel(FavoriteColorPanel);
            SaveColorButton.IsDefault = true;
            CancelColorButton.IsCancel = true;
            FavoriteColorInput.Focus();
            FavoriteColorInput.SelectAll();
        }

        private void ShowPanel(StackPanel panel)
        {
            SettingsMenuPanel.Visibility = GetPanelVisibility(SettingsMenuPanel, panel);
            AvatarPickerPanel.Visibility = GetPanelVisibility(AvatarPickerPanel, panel);
            FavoriteColorPanel.Visibility = GetPanelVisibility(FavoriteColorPanel, panel);
            ClearDefaultAndCancelButtons();
        }

        private static Visibility GetPanelVisibility(StackPanel candidate, StackPanel shownPanel)
        {
            return candidate == shownPanel ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ClearDefaultAndCancelButtons()
        {
            CloseSettingsButton.IsCancel = false;
            SaveAvatarButton.IsDefault = false;
            CancelAvatarButton.IsCancel = false;
            SaveColorButton.IsDefault = false;
            CancelColorButton.IsCancel = false;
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
                // TODO: Log this error with log4net (Phase A4).
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (Exception ex) when (ex is CommunicationException || ex is TimeoutException)
            {
                // TODO: Log this error with log4net (Phase A4).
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
            AvatarChanged?.Invoke(this, EventArgs.Empty);
            Closed?.Invoke(this, EventArgs.Empty);
        }

        private static bool IsValidFavoriteColor(string color)
        {
            return Regex.IsMatch(color, FavoriteColorPattern);
        }

        private static SolidColorBrush CreateBrush(string hexColorCode)
        {
            Color color = (Color)ColorConverter.ConvertFromString(hexColorCode);

            return new SolidColorBrush(color);
        }

        private void SetFavoriteColorFormEnabled(bool isEnabled)
        {
            FavoriteColorInput.IsEnabled = isEnabled;
            SaveColorButton.IsEnabled = isEnabled;
            CancelColorButton.IsEnabled = isEnabled;
        }

        private async Task UpdateFavoriteColorAsync(string newColor)
        {
            ProfileServiceClient client = new ProfileServiceClient();

            try
            {
                UpdateFavoriteColorStatus status =
                    await client.UpdateFavoriteColorAsync(SessionStore.SessionToken, newColor);
                ShowUpdateFavoriteColorStatus(status, newColor);
            }
            catch (FaultException<ServiceFault> fault)
            {
                // TODO: Log this error with log4net (Phase A4).
                ServiceErrorReporter.Report(fault.Detail.ErrorCode);
            }
            catch (Exception ex) when (ex is CommunicationException || ex is TimeoutException)
            {
                // TODO: Log this error with log4net (Phase A4).
                FavoriteColorMessage.Text = Strings.ServerConnectionErrorMessage;
            }
            finally
            {
                ServiceClientCloser.Close(client);
            }
        }

        private void ShowUpdateFavoriteColorStatus(UpdateFavoriteColorStatus status, string newColor)
        {
            if (status == UpdateFavoriteColorStatus.InvalidColor)
            {
                FavoriteColorMessage.Text = Strings.InvalidColorMessage;
                return;
            }

            SessionStore.UpdateFavoriteColor(newColor);
            FavoriteColorChanged?.Invoke(this, EventArgs.Empty);
            Closed?.Invoke(this, EventArgs.Empty);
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
