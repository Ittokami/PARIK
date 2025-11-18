using Microsoft.Maui.Graphics;
using System.Globalization;

namespace PARIK.Converters
{
    public class BoolToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool ativo = (bool)value;
            return ativo ? Colors.LimeGreen : Colors.DarkRed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
