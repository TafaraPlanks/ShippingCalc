using System;
using System.Globalization;
using System.Windows.Data;

namespace ShippingCostCalculator.Converters
{
    public class BooleanToThemeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isDarkTheme)
            {
                return isDarkTheme ? "Dark" : "Light";
            }
            return "Light";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}