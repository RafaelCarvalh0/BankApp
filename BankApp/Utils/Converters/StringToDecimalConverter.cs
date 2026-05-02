using System.Globalization;

namespace BankApp.Utils.Converters
{
    public class StringToDecimalConverter : IValueConverter
    {
        // Converte string -> decimal
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return string.Empty;

            // Deixa o Behavior cuidar da máscara
            return value.ToString();
        }

        // Converte decimal -> string (no sentido inverso)
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return 0m;

            string str = value.ToString();

            if (string.IsNullOrWhiteSpace(str))
                return 0m;

            // Tenta converter usando a cultura atual (provavelmente pt-BR)
            if (decimal.TryParse(str, NumberStyles.Number, culture, out decimal result))
            {
                return result;
            }

            // Se falhar, tenta com InvariantCulture
            if (decimal.TryParse(str, NumberStyles.Number, CultureInfo.InvariantCulture, out result))
            {
                return result;
            }

            // Se não conseguir converter, retorna 0 ou lança exceção
            return 0m;
        }
    }
}
