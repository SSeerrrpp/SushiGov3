using System;
using System.Windows;
using System.Windows.Controls;

namespace SushiGo.Client.Views.AccountSettings
{
    public partial class AccountSettingsMenuView : UserControl
    {
        public AccountSettingsMenuView()
        {
            InitializeComponent();
        }

        public event EventHandler AvatarRequested;

        public event EventHandler FavoriteColorRequested;

        public event EventHandler CloseRequested;

        public void Activate()
        {
            CloseSettingsButton.IsCancel = true;
            ChangeAvatarButton.Focus();
        }

        public void Deactivate()
        {
            CloseSettingsButton.IsCancel = false;
        }

        private void ChangeAvatarButton_Click(object sender, RoutedEventArgs e)
        {
            AvatarRequested?.Invoke(this, EventArgs.Empty);
        }

        private void ChangeColorButton_Click(object sender, RoutedEventArgs e)
        {
            FavoriteColorRequested?.Invoke(this, EventArgs.Empty);
        }

        private void CloseSettingsButton_Click(object sender, RoutedEventArgs e)
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
