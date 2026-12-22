using System;
using System.Collections.Generic;
using System.Globalization;
using Lab.Interfaces;

namespace Lab.Implementations.GenCode1
{
    public class CurrencyConverterGen1 : ICurrencyConverter
    {
        private const decimal MaxAmount = 1000000000m;
        private const decimal MaxRate = 1000000m;
        private const int HistoryLimit = 100;

        private readonly Dictionary<string, decimal> _rates =
            new Dictionary<string, decimal> { { "RUB", 1m }, { "USD", 90m }, { "EUR", 100m }, { "CNY", 12.5m } };
        private readonly List<string> _history = new List<string>();

        public void SetRate(string code, decimal rateToRub)
        {
            var key = Normalize(code);
            if (key == "RUB") throw new ArgumentException("Курс RUB изменить нельзя");
            if (rateToRub <= 0 || rateToRub > MaxRate) throw new ArgumentException("Недопустимый курс");
            _rates[key] = rateToRub;
        }

        public decimal Convert(decimal amount, string from, string to)
        {
            if (amount < 0 || amount > MaxAmount) throw new ArgumentException("Недопустимая сумма");
            var source = Known(from);
            var target = Known(to);
            var result = Math.Round(amount * _rates[source] / _rates[target], 2, MidpointRounding.AwayFromZero);
            _history.Add(string.Format(CultureInfo.InvariantCulture, "{0:0.00} {1} -> {2:0.00} {3}", amount, source, result, target));
            if (_history.Count > HistoryLimit) _history.RemoveAt(0);
            return result;
        }

        public string[] GetHistory() { return _history.ToArray(); }

        public void ClearHistory() { _history.Clear(); }

        private static string Normalize(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Код валюты не задан");
            return code.Trim().ToUpperInvariant();
        }

        private string Known(string code)
        {
            var key = Normalize(code);
            if (!_rates.ContainsKey(key)) throw new ArgumentException("Неизвестная валюта: " + key);
            return key;
        }
    }
}
