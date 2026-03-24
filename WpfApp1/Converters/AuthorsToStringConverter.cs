using System;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using LibraryApp.Models;

namespace LibraryApp.Converters
{
    public class AuthorsToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is IEnumerable<Author> authors && authors.Any())
            {
                return string.Join(", ", authors.Select(a => a.FullName));
            }
            return "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}