using System;
using System.ServiceModel;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SushiGo.Client.Properties;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;

namespace SushiGo.Client.Views.AccountSettings
{
    public partial class FavoriteColorView : UserControl
    {
        private const string FavoriteColorPattern = @"^#[0-9A-Fa-f]{6}$";

        public FavoriteColorView()
        {
            InitializeComponent();
        }

        public event EventHandler FavoriteColorSaved;

        public event EventHandler Cancelled;

        public void Activate()
        {
            FavoriteColorInput.Text = SessionStore.FavoriteColor;
            FavoriteColorMessage.Text = string.Empty;
            SaveColorButton.IsDefault = true;
            CancelColorButton.IsCancel = true;
            FavoriteColorInput.Focus();
            FavoriteColorInput.SelectAll();
        }

        public void Deactivate()
        {
            SaveColorButton.IsDefault = false;
            CancelColorButton.IsCancel = false;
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
            Cancelled?.Invoke(this, EventArgs.Empty);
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
            FavoriteColorSaved?.Invoke(this, EventArgs.Empty);
        }
    }
}
