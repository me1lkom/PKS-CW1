using System;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using LibraryApp.Models;

namespace LibraryApp.Converters
{
    public class GenresToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is IEnumerable<Genre> genres && genres.Any())
            {
                return string.Join(", ", genres.Select(g => g.Name));
            }
            return "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}