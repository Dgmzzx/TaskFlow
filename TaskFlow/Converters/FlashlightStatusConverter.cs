using System.Globalization;

namespace TaskFlow.Converters
{
    public class FlashlightStatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isOn)
            {
                return isOn ? "Encendida" : "Apagada";
            }
            return "Apagada";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}