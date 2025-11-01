using CurrencyConvereter.Interface;
using CurrencyConvereter.Model;

namespace CurrencyConvereter.Services
{
    public class CurrencyService : ICurrencyService
    {
        private readonly IExchangeRateProvider _rateProvider;

        public CurrencyService(IExchangeRateProvider rateProvider)
        {
            _rateProvider = rateProvider;
        }

        public ConvertResponse Convert(string sourceCurrency, string targetCurrency, decimal amount)
        {
            if (string.IsNullOrWhiteSpace(sourceCurrency)) throw new ArgumentException("sourceCurrency is required");
            if (string.IsNullOrWhiteSpace(targetCurrency)) throw new ArgumentException("targetCurrency is required");

            var rate = _rateProvider.GetRate(sourceCurrency, targetCurrency);
            if (rate == null)
            {
                throw new($"Conversion from {sourceCurrency} to {targetCurrency} is not supported.");
            }

            // Decimal math: converted = amount * rate
            var converted = Decimal.Multiply(amount, rate.Value);

            return new ConvertResponse
            {
                ExchangeRate = rate.Value,
                ConvertedAmount = Decimal.Round(converted, 6) // 6 decimal places for safety
            };
        }
    }
}
