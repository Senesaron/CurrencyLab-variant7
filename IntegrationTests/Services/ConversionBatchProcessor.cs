using System;
using System.Collections.Generic;
using System.Linq;
using Lab.Interfaces;

namespace IntegrationTests.Services
{
    public class ConversionBatchProcessor
    {
        private readonly ICurrencyConverter _converter;

        public ConversionBatchProcessor(ICurrencyConverter converter) { _converter = converter; }

        public decimal[] ConvertMany(IEnumerable<decimal> amounts, string from, string to)
        {
            return amounts.Select(a => _converter.Convert(a, from, to)).ToArray();
        }

        public string GenerateReport()
        {
            var history = _converter.GetHistory();
            if (history.Length == 0) return "История пуста.";
            return "Операций: " + history.Length + ", последняя: " + history[history.Length - 1] + ".";
        }
    }
}
