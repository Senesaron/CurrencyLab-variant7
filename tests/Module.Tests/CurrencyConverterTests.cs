using System;
using NUnit.Framework;
using Lab.Implementations;

namespace Module.Tests
{
    [TestFixture]
    public class CurrencyConverterTests
    {
        private CurrencyConverter _sut;

        [SetUp]
        public void SetUp() { _sut = new CurrencyConverter(); }

        [TestCase("100", "USD", "RUB", "9000")]
        [TestCase("9000", "RUB", "EUR", "90")]
        [TestCase("10", "EUR", "USD", "11.11")]
        [TestCase("0", "USD", "RUB", "0")]
        [TestCase("1000000000", "RUB", "RUB", "1000000000")]
        [TestCase("0.05", "CNY", "RUB", "0.63")]
        [TestCase("5", " usd ", "rub", "450")]
        public void Convert_Valid(string amount, string from, string to, string expected)
        {
            Assert.That(_sut.Convert(D(amount), from, to), Is.EqualTo(D(expected)));
        }

        [TestCase("-0.01", "USD", "RUB")]
        [TestCase("1000000000.01", "USD", "RUB")]
        [TestCase("1", "XXX", "RUB")]
        [TestCase("1", "USD", "")]
        [TestCase("1", null, "RUB")]
        public void Convert_Invalid_Throws(string amount, string from, string to)
        {
            Assert.Throws<ArgumentException>(() => _sut.Convert(D(amount), from, to));
            Assert.That(_sut.GetHistory().Length, Is.EqualTo(0));
        }

        [TestCase("0")]
        [TestCase("-1")]
        [TestCase("1000001")]
        public void SetRate_Invalid_Throws(string rate)
        {
            Assert.Throws<ArgumentException>(() => _sut.SetRate("USD", D(rate)));
        }

        [Test]
        public void SetRate_Rub_Throws()
        {
            Assert.Throws<ArgumentException>(() => _sut.SetRate("RUB", 2m));
        }

        [Test]
        public void SetRate_ChangesResult()
        {
            _sut.SetRate("USD", 80m);
            Assert.That(_sut.Convert(2m, "USD", "RUB"), Is.EqualTo(160m));
        }

        [Test]
        public void History_FormatAndClear()
        {
            _sut.Convert(100m, "USD", "RUB");
            Assert.That(_sut.GetHistory(), Is.EqualTo(new[] { "100.00 USD -> 9000.00 RUB" }));
            _sut.ClearHistory();
            Assert.That(_sut.GetHistory().Length, Is.EqualTo(0));
        }

        [Test]
        public void History_IsLimitedTo100()
        {
            for (var i = 1; i <= 101; i++) _sut.Convert(i, "RUB", "RUB");
            Assert.That(_sut.GetHistory().Length, Is.EqualTo(100));
            Assert.That(_sut.GetHistory()[0], Is.EqualTo("2.00 RUB -> 2.00 RUB"));
        }

        private static decimal D(string value)
        {
            return decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
