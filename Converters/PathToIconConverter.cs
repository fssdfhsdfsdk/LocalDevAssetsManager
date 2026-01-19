using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using LocalDevAssetsManager.Services;

namespace LocalDevAssetsManager.Converters
{
    public class PathToIconConverter : IValueConverter
    {
        private static readonly ExternalToolService _service = new ExternalToolService();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string path)
            {
                return _service.GetIconForFile(path);
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
