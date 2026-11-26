using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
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

        public void ShowPlayer(RoomPlayer player, bool isHost)
        {
            ColorEllipse.Fill = CreateBrush(player.FavoriteColor);
            AvatarImage.Source = AvatarResources.GetAvatar(player.AvatarId);
            UsernameText.Text = player.Username;
            UsernameText.FontWeight = isHost ? FontWeights.Bold : FontWeights.Normal;
            EmptyPanel.Visibility = Visibility.Collapsed;
            PlayerPanel.Visibility = Visibility.Visible;
        }

        public void ShowEmpty()
        {
            UsernameText.Text = string.Empty;
            PlayerPanel.Visibility = Visibility.Collapsed;
            EmptyPanel.Visibility = Visibility.Visible;
        }

        private static Brush CreateBrush(string hexColor)
        {
            Color color = (Color)ColorConverter.ConvertFromString(hexColor);
            return new SolidColorBrush(color);
        }
    }
}