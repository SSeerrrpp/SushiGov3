using System;
using System.Globalization;
using System.Windows.Data;
using SushiGo.Client.Assets;

namespace SushiGo.Client.Converters
{
    public class AvatarIdToImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is byte avatarId ? AvatarResources.GetAvatar(avatarId) : null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
