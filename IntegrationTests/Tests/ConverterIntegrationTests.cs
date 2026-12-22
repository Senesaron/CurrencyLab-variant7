using System;
using System.Collections.Generic;
using NUnit.Framework;
using Lab.Interfaces;
using Lab.Implementations.GenCode1;
using Lab.Implementations.GenCode2;
using Lab.Implementations.GenCode3;
using IntegrationTests.Services;

namespace IntegrationTests
{
    [TestFixture]
    public class ConverterIntegrationTests
    {
        // Передаётся фабрика, а не объект: каждый тест получает новый экземпляр (изоляция)
        private static IEnumerable<TestCaseData> Implementations()
        {
            yield return new TestCaseData((Func<ICurrencyConverter>)(() => new CurrencyConverterGen1())).SetName("{m}_Gen1");
            yield return new TestCaseData((Func<ICurrencyConverter>)(() => new CurrencyConverterGen2())).SetName("{m}_Gen2");
            yield return new TestCaseData((Func<ICurrencyConverter>)(() => new CurrencyConverterGen3())).SetName("{m}_Gen3");
        }

        // Пустой набор. Вход: нет операций. Ожидается: "История пуста."
        [TestCaseSource("Implementations")]
        public void EmptyHistory(Func<ICurrencyConverter> create)
        {
            Assert.That(new ConversionBatchProcessor(create()).GenerateReport(), Is.EqualTo("История пуста."));
        }

        // Валидные данные. Вход: 1 и 2 USD в RUB. Ожидается: 90, 180 и 2 операции в отчёте.
        [TestCaseSource("Implementations")]
        public void ValidBatch(Func<ICurrencyConverter> create)
        {
            var service = new ConversionBatchProcessor(create());
            Assert.That(service.ConvertMany(new[] { 1m, 2m }, "USD", "RUB"), Is.EqualTo(new[] { 90m, 180m }));
            Assert.That(service.GenerateReport(), Is.EqualTo("Операций: 2, последняя: 2.00 USD -> 180.00 RUB."));
        }

        // Невалидные данные. Вход: -1 USD. Ожидается: ArgumentException, история пуста.
        [TestCaseSource("Implementations")]
        public void NegativeAmount(Func<ICurrencyConverter> create)
        {
            var service = new ConversionBatchProcessor(create());
            Assert.Throws<ArgumentException>(() => service.ConvertMany(new[] { -1m }, "USD", "RUB"));
            Assert.That(service.GenerateReport(), Is.EqualTo("История пуста."));
        }

        // Побочные эффекты. Вход: новый курс USD=80, затем очистка. Ожидается: сервис видит изменения.
        [TestCaseSource("Implementations")]
        public void StateChangesAreVisible(Func<ICurrencyConverter> create)
        {
            var converter = create();
            var service = new ConversionBatchProcessor(converter);
            converter.SetRate("USD", 80m);
            Assert.That(service.ConvertMany(new[] { 1m }, "USD", "RUB"), Is.EqualTo(new[] { 80m }));
            converter.ClearHistory();
            Assert.That(service.GenerateReport(), Is.EqualTo("История пуста."));
        }

        // Граница: 101 операция. Ожидается: в истории остаётся 100.
        [TestCaseSource("Implementations")]
        public void HistoryLimit(Func<ICurrencyConverter> create)
        {
            var service = new ConversionBatchProcessor(create());
            for (var i = 1; i <= 101; i++) service.ConvertMany(new[] { (decimal)i }, "RUB", "RUB");
            Assert.That(service.GenerateReport(), Is.EqualTo("Операций: 100, последняя: 101.00 RUB -> 101.00 RUB."));
        }

        // Граница округления и формат кода. Вход: 0.05 " cny ". Ожидается: 0.63.
        [TestCaseSource("Implementations")]
        public void MidpointAndCodeFormat(Func<ICurrencyConverter> create)
        {
            var service = new ConversionBatchProcessor(create());
            Assert.That(service.ConvertMany(new[] { 0.05m }, " cny ", "rub"), Is.EqualTo(new[] { 0.63m }));
        }
    }
}
