namespace CurrencyConvereter.Interface
{
    public interface IExchangeRateProvider
    {
        /// <summary>
        /// Returns the exchange rate for converting from one currency to another.
        /// If the rate is not found, returns null.
        /// </summary>
        decimal? GetRate(string sourceCurrency, string targetCurrency);
    }
}
