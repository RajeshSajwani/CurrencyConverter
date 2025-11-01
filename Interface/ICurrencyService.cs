using CurrencyConvereter.Model;

namespace CurrencyConvereter.Interface
{
    public interface ICurrencyService
    {
        ConvertResponse Convert(string sourceCurrency, string targetCurrency, decimal amount);
    }
}
