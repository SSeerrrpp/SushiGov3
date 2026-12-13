using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SushiGo.Client.ServiceAccess;
using SushiGo.Client.SushiGoServer;
using SushiGo.Client.Views.Shared;

namespace SushiGo.Client.Views.Room
{
    public partial class PlayerSlotView : UserControl
    {
        public PlayerSlotView()
        {
            InitializeComponent();
        }

        public event EventHandler InviteRequested;

        public void ShowPlayer(RoomPlayer player, bool isHost)
        {
            ColorEllipse.Fill = CreateBrush(player.FavoriteColor);
            AvatarImage.Source = AvatarResources.GetAvatar(player.AvatarId);
            UsernameText.Text = player.Username;
            UsernameText.FontWeight = isHost ? FontWeights.Bold : FontWeights.Normal;
            InviteButton.Visibility = Visibility.Collapsed;
            PlayerPanel.Visibility = Visibility.Visible;
        }

        public void ShowEmpty()
        {
            UsernameText.Text = string.Empty;
            PlayerPanel.Visibility = Visibility.Collapsed;
            InviteButton.Visibility = SessionStore.IsGuest ? Visibility.Collapsed : Visibility.Visible;
        }

        private void InviteButton_Click(object sender, RoutedEventArgs e)
        {
            InviteRequested?.Invoke(this, EventArgs.Empty);
        }

        private static Brush CreateBrush(string hexColor)
        {
            Color color = (Color)ColorConverter.ConvertFromString(hexColor);
            return new SolidColorBrush(color);
        }
    }
}