using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApp.Utils.Converters
{
    public class CpfCnpjMaskConverter : IValueConverter
    {
        public object Convert(object? value, Type? targetType, object? parameter, CultureInfo? culture)
        {
            //var input = value?.ToString() ?? string.Empty;
            //var digits = new string(input.Where(char.IsDigit).ToArray());

            //if (digits.Length is 11)
            //    return ApplyCpfMask(digits);

            //return input;

            if (value == null)
                return string.Empty;

            // Deixa o Behavior cuidar da máscara
            return value.ToString();
            //else
            //    return ApplyCnpjMask(digits);
        }

        public object ConvertBack(object? value, Type? targetType, object? parameter, CultureInfo culture)
        {
            var masked = value?.ToString() ?? "";
            return new string(masked.Where(char.IsDigit).ToArray()); // retorna limpo para o ViewModel
        }

        private string ApplyCpfMask(string input)
        {
            //if (input.Length <= 3)
            //    return input;

            //else if (input.Length is 6)
            //    return $"{input.Substring(0, 3)}.{input.Substring(3)}";

            //else if (input.Length is 9)
            //    return $"{input.Substring(0, 3)}.{input.Substring(3, 3)}.{input.Substring(6)}";

            //else if (input.Length is 11)
                return $"{input.Substring(0, 3)}.{input.Substring(3, 3)}.{input.Substring(6, 3)}-{input.Substring(9)}";

            //return input;
        }

        private string ApplyCnpjMask(string input)
        {
            if (input.Length <= 2)
                return input;
            if (input.Length <= 5)
                return $"{input[..2]}.{input[2..]}";
            if (input.Length <= 8)
                return $"{input[..2]}.{input[2..5]}.{input[5..]}";
            if (input.Length <= 12)
                return $"{input[..2]}.{input[2..5]}.{input[5..8]}/{input[8..]}";
            return $"{input[..2]}.{input[2..5]}.{input[5..8]}/{input[8..12]}-{input[12..]}";
        }
    }

}
