using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace LocalDevAssetsManager.Converters
{
    public class BooleanToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isSelected && isSelected)
            {
                return System.Windows.Media.Brushes.Blue; // Highlight color
            }
            return System.Windows.Media.Brushes.Transparent; // Default color
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}