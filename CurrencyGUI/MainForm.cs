using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Lab.Interfaces;
using Lab.Implementations.GenCode1;

namespace CurrencyGUI
{
    public class MainForm : Form
    {
        // В сборку входит только лучшая реализация по итогам модульных тестов
        private readonly ICurrencyConverter _converter = new CurrencyConverterGen1();

        private readonly TextBox _amount = new TextBox { Name = "amount" };
        private readonly ComboBox _from = new ComboBox { Name = "from" };
        private readonly ComboBox _to = new ComboBox { Name = "to" };
        private readonly TextBox _rate = new TextBox { Name = "rate" };
        private readonly Button _convert = new Button { Name = "convert", Text = "Конвертировать" };
        private readonly Button _setRate = new Button { Name = "setRate", Text = "Задать курс «Из»" };
        private readonly Button _clear = new Button { Name = "clear", Text = "Очистить историю" };
        private readonly Label _result = new Label { Name = "result" };
        private readonly Label _error = new Label { Name = "error", ForeColor = Color.Firebrick };
        private readonly Label _report = new Label { Name = "report" };
        private readonly ListBox _history = new ListBox { Name = "history" };

        public MainForm()
        {
            Text = "Конвертер валют";
            ClientSize = new Size(440, 450);
            MinimumSize = Size;

            Add(new Label { Text = "Сумма" }, 16, 18, 80);
            Add(_amount, 110, 14, 310);
            Add(new Label { Text = "Из" }, 16, 52, 80);
            Add(_from, 110, 48, 110);
            Add(new Label { Text = "В" }, 250, 52, 30);
            Add(_to, 290, 48, 130);
            Add(_convert, 110, 84, 310);
            Add(_result, 16, 120, 404);
            Add(_error, 16, 144, 404);
            Add(new Label { Text = "Курс к RUB" }, 16, 178, 90);
            Add(_rate, 110, 174, 110);
            Add(_setRate, 240, 172, 180);
            Add(_history, 16, 212, 404);
            _history.Height = 160;
            _history.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Add(_report, 16, 382, 404);
            Add(_clear, 16, 410, 180);
            _report.Anchor = _clear.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            foreach (var box in new[] { _from, _to }) box.Items.AddRange(new object[] { "RUB", "USD", "EUR", "CNY" });
            _from.Text = "USD";
            _to.Text = "RUB";
            AcceptButton = _convert;

            _convert.Click += (s, e) => Run(() =>
            {
                var value = _converter.Convert(Parse(_amount.Text), _from.Text, _to.Text);
                _result.Text = "Результат: " + value.ToString("0.00", CultureInfo.InvariantCulture) + " " + _to.Text.Trim().ToUpperInvariant();
            });
            _setRate.Click += (s, e) => Run(() =>
            {
                _converter.SetRate(_from.Text, Parse(_rate.Text));
                _result.Text = "Курс обновлён";
            });
            _clear.Click += (s, e) => Run(() =>
            {
                _converter.ClearHistory();
                _result.Text = "";
            });
            RefreshHistory();
        }

        private void Add(Control control, int x, int y, int width)
        {
            control.Location = new Point(x, y);
            control.Width = width;
            Controls.Add(control);
        }

        private static decimal Parse(string text)
        {
            decimal value;
            var styles = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint |
                         NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;
            if (!decimal.TryParse((text ?? "").Replace(',', '.'), styles, CultureInfo.InvariantCulture, out value))
                throw new ArgumentException("Введите число, например 100 или 10,5");
            return value;
        }

        private void Run(Action action)
        {
            try
            {
                _error.Text = "";
                action();
            }
            catch (ArgumentException ex)
            {
                _result.Text = "";
                _error.Text = ex.Message;
            }
            RefreshHistory();
        }

        private void RefreshHistory()
        {
            var items = _converter.GetHistory();
            _history.Items.Clear();
            _history.Items.AddRange(items);
            _report.Text = items.Length == 0 ? "История пуста." : "Операций: " + items.Length;
        }
    }
}
