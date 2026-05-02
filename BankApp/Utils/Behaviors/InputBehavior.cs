using BankApp.Core.Utils.Converters;
using CommunityToolkit.Maui.Behaviors;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UraniumUI.Material.Controls;

namespace BankApp.Utils.Behaviors
{
    public class NumericValidationBehavior : Behavior<InputView>
    {
        protected override void OnAttachedTo(InputView inputView)
        {
            inputView.TextChanged += OnTextChanged;
            base.OnAttachedTo(inputView);
        }

        protected override void OnDetachingFrom(InputView inputView)
        {
            inputView.TextChanged -= OnTextChanged;
            base.OnDetachingFrom(inputView);
        }

        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(e.NewTextValue))
                return;

            var input = (InputView)sender;
            input.Text = new string(e.NewTextValue.Where(char.IsDigit).ToArray());
        }
    }

    /// <summary>
    /// Behavior para formatar mascara de CPF.
    /// Utiliza Dispatcher para evitar crash no Android quando o Text é alterado dentro do evento TextChanged.
    /// </summary>
    public class CpfFormatterBehavior : Behavior<Entry>
    {
        private bool _isUpdating; // Evita loop de reentrância

        protected override void OnAttachedTo(Entry entry)
        {
            base.OnAttachedTo(entry);
            entry.TextChanged += OnTextChanged;
        }

        protected override void OnDetachingFrom(Entry entry)
        {
            base.OnDetachingFrom(entry);
            entry.TextChanged -= OnTextChanged;
        }

        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isUpdating) return;
            if (sender is not Entry entry) return;

            try
            {
                _isUpdating = true;

                // ✅ Protege contra null para evitar ArgumentNullException
                string newValue = e.NewTextValue ?? string.Empty;

                // Remove caracteres que não sejam dígitos
                string digits = new string(newValue.Where(char.IsDigit).ToArray());

                if (digits.Length > 11)
                    digits = digits.Substring(0, 11);

                // Aplica máscara de CPF
                string formatted = ApplyCpfMask(digits);

                // Evita loop: só altera se for diferente
                if (entry.Text != formatted)
                {
                    entry.Dispatcher.Dispatch(() =>
                    {
                        entry.Text = formatted;
                    });
                }
            }
            finally
            {
                // ✅ Mesmo que algo dê errado, sempre libera o flag
                _isUpdating = false;
            }
        }


        private string ApplyCpfMask(string input)
        {
            if (input.Length <= 3) return input;
            if (input.Length <= 6) return $"{input.Substring(0, 3)}.{input.Substring(3)}";
            if (input.Length <= 9) return $"{input.Substring(0, 3)}.{input.Substring(3, 3)}.{input.Substring(6)}";
            return $"{input.Substring(0, 3)}.{input.Substring(3, 3)}.{input.Substring(6, 3)}-{input.Substring(9)}";
        }
    }

    /// <summary>
    /// Behavior para formatar valores como moeda (R$) em tempo real.
    /// Utiliza Dispatcher para evitar crash no Android quando o Text é alterado dentro do evento TextChanged.
    /// </summary>
    public class CurrencyFormatterBehavior : Behavior<Entry>
    {
        protected override void OnAttachedTo(Entry entry)
        {
            entry.TextChanged += OnTextChanged;
            base.OnAttachedTo(entry);
        }

        protected override void OnDetachingFrom(Entry entry)
        {
            entry.TextChanged -= OnTextChanged;
            base.OnDetachingFrom(entry);
        }

        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is not Entry entry) return;

            // ✅ Protege contra null para evitar ArgumentNullException
            string newValue = e.NewTextValue ?? string.Empty;

            // Remove caracteres que não sejam dígitos
            string digits = new string(newValue.Where(char.IsDigit).ToArray());

            if (string.IsNullOrEmpty(digits))
            {
                entry.Text = string.Empty;
                return;
            }

            if (decimal.TryParse(digits, out decimal value))
            {
                value /= 100;

                string formatted = value.ToString("N2", new CultureInfo("pt-BR"));

                // Evita loop: só altera se for diferente
                if (entry.Text != formatted)
                {
                    entry.Dispatcher.Dispatch(() =>
                    {
                        entry.Text = formatted;
                    });
                }
            }
            else
            {
                entry.Text = string.Empty;
            }
        }
    }
}
