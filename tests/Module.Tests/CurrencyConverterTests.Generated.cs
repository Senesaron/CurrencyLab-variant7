// AUTO-GENERATED. DO NOT EDIT. Source: spec/converter.yaml
using System;
using System.Globalization;
using NUnit.Framework;
using Lab.Implementations;

namespace Module.Tests
{
    [TestFixture]
    public class CurrencyConverterGeneratedTests
    {
        private CurrencyConverter _sut;

        [SetUp]
        public void SetUp() { _sut = new CurrencyConverter(); }

        [TestCase("100", "USD", "RUB", "9000", TestName = "Convert_UsdToRub")]
        [TestCase("10", "EUR", "USD", "11.11", TestName = "Convert_EurToUsd")]
        [TestCase("0", "USD", "EUR", "0", TestName = "Convert_Zero")]
        [TestCase("0.05", "CNY", "RUB", "0.63", TestName = "Convert_Midpoint")]
        [TestCase("1", "usd", "rub", "90", TestName = "Convert_LowerCase")]
        [TestCase("1000000000", "RUB", "RUB", "1000000000", TestName = "Convert_MaxAmount")]
        // Требования: FR-1, FR-4
        // Pre: 0 <= amount <= 1e9 && from, to - известные валюты
        // Post: result == round(amount * rate[from] / rate[to], 2)
        public void Convert(string amount, string from, string to, string expected)
        {
            // Arrange: новый объект создаётся в SetUp
            // Act
            var result = _sut.Convert(decimal.Parse(amount, CultureInfo.InvariantCulture), from, to);
            // Assert
            Assert.That(result, Is.EqualTo(decimal.Parse(expected, CultureInfo.InvariantCulture)));
        }

        [TestCase("-1", "USD", "RUB", TestName = "ConvertInvalid_Negative")]
        [TestCase("1000000001", "USD", "RUB", TestName = "ConvertInvalid_TooLarge")]
        [TestCase("1", "ABC", "RUB", TestName = "ConvertInvalid_Unknown")]
        [TestCase("1", "USD", " ", TestName = "ConvertInvalid_EmptyCode")]
        [TestCase("1", null, "RUB", TestName = "ConvertInvalid_NullCode")]
        // Требования: FR-2, NFR-1
        // Pre: нарушено
        // Post: ArgumentException, история не изменилась
        public void ConvertInvalid(string amount, string from, string to)
        {
            // Arrange: новый объект создаётся в SetUp
            // Act + Assert
            Assert.Throws<ArgumentException>(() => _sut.Convert(decimal.Parse(amount, CultureInfo.InvariantCulture), from, to));
            Assert.That(_sut.GetHistory().Length, Is.EqualTo(0));
        }

        [TestCase("USD", "0", TestName = "SetRateInvalid_ZeroRate")]
        [TestCase("USD", "-5", TestName = "SetRateInvalid_NegativeRate")]
        [TestCase("RUB", "2", TestName = "SetRateInvalid_ChangeRub")]
        // Требования: FR-3, NFR-1
        // Pre: нарушено
        // Post: ArgumentException
        public void SetRateInvalid(string code, string rate)
        {
            // Arrange: новый объект создаётся в SetUp
            // Act + Assert
            Assert.Throws<ArgumentException>(() => _sut.SetRate(code, decimal.Parse(rate, CultureInfo.InvariantCulture)));
            Assert.That(_sut.GetHistory().Length, Is.EqualTo(0));
        }
    }
}
