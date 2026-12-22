namespace Lab.Interfaces
{
    public interface ICurrencyConverter
    {
        void SetRate(string code, decimal rateToRub);
        decimal Convert(decimal amount, string from, string to);
        string[] GetHistory();
        void ClearHistory();
    }
}
