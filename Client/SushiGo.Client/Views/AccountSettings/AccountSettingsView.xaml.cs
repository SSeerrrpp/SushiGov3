using System;
using System.Windows;
using System.Windows.Controls;

namespace SushiGo.Client.Views.AccountSettings
{
    public partial class AccountSettingsView : UserControl
    {
        public AccountSettingsView()
        {
            InitializeComponent();
        }

        public event EventHandler AvatarChanged;

        public event EventHandler FavoriteColorChanged;

        public event EventHandler Closed;

        public void ShowMenu()
        {
            ShowPanel(SettingsMenuView);
            SettingsMenuView.Activate();
        }

        private void SettingsMenuView_AvatarRequested(object sender, EventArgs e)
        {
            ShowPanel(AvatarPickerView);
            AvatarPickerView.Activate();
        }

        private void SettingsMenuView_FavoriteColorRequested(object sender, EventArgs e)
        {
            ShowPanel(FavoriteColorView);
            FavoriteColorView.Activate();
        }

        private void SettingsMenuView_CloseRequested(object sender, EventArgs e)
        {
            Closed?.Invoke(this, EventArgs.Empty);
        }

        private void SettingsPanel_Cancelled(object sender, EventArgs e)
        {
            ShowMenu();
        }

        private void AvatarPickerView_AvatarSaved(object sender, EventArgs e)
        {
            AvatarChanged?.Invoke(this, EventArgs.Empty);
            Closed?.Invoke(this, EventArgs.Empty);
        }

        private void FavoriteColorView_FavoriteColorSaved(object sender, EventArgs e)
        {
            FavoriteColorChanged?.Invoke(this, EventArgs.Empty);
            Closed?.Invoke(this, EventArgs.Empty);
        }

        private void ShowPanel(UserControl shownPanel)
        {
            SettingsMenuView.Deactivate();
            AvatarPickerView.Deactivate();
            FavoriteColorView.Deactivate();

            SettingsMenuView.Visibility = GetPanelVisibility(SettingsMenuView, shownPanel);
            AvatarPickerView.Visibility = GetPanelVisibility(AvatarPickerView, shownPanel);
            FavoriteColorView.Visibility = GetPanelVisibility(FavoriteColorView, shownPanel);
        }

        private static Visibility GetPanelVisibility(UserControl candidate, UserControl shownPanel)
        {
            return candidate == shownPanel ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
