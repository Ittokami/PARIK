using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PARIK.Converters
{
    public class StatusColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return Colors.Gray;

            string status = value.ToString().ToLower();
            return status switch
            {
                "em andamento" => Color.FromArgb("#e6b800"), // amarelo
                "concluída" => Color.FromArgb("#00b300"),    // verde
                "pendente" => Color.FromArgb("#e67e22"),     // laranja
                _ => Colors.Gray
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }
}
