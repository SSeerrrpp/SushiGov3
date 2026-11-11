using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SushiGov3.SushiGoServer;

namespace SushiGov3.Views
{
    public partial class PlayerSlotView : UserControl
    {
        public PlayerSlotView()
        {
            InitializeComponent();
        }

        public void ShowPlayer(RoomPlayer player, bool isHost)
        {
            Brush favoriteColorBrush = CreateBrush(player.FavoriteColor);
            HeadEllipse.Fill = favoriteColorBrush;
            BodyEllipse.Fill = favoriteColorBrush;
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