using CurrencyConvereter.Interface;
using System.Text.Json;

namespace CurrencyConvereter.Services
{
    public class ExchangeRateProvider : IExchangeRateProvider
    {
        private readonly Dictionary<string, decimal> _rates;

        public ExchangeRateProvider(string jsonFilePath)
        {
            _rates = LoadRates(jsonFilePath);
            OverrideWithEnvironmentVariables(_rates);
        }

        public decimal? GetRate(string sourceCurrency, string targetCurrency)
        {
            if (sourceCurrency.Equals(targetCurrency, StringComparison.OrdinalIgnoreCase))
                return 1m;

            string key = $"{sourceCurrency.ToUpper()}_TO_{targetCurrency.ToUpper()}";

            if (_rates.TryGetValue(key, out decimal rate))
                return rate;

            return null; // not found
        }

        private Dictionary<string, decimal> LoadRates(string filePath)
        {
            if (!File.Exists(filePath))
                return new Dictionary<string, decimal>();

            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<Dictionary<string, decimal>>(json)
                   ?? new Dictionary<string, decimal>();
        }

        private void OverrideWithEnvironmentVariables(Dictionary<string, decimal> rates)
        {
            foreach (var envVar in Environment.GetEnvironmentVariables().Cast<System.Collections.DictionaryEntry>())
            {
                string key = envVar.Key.ToString() ?? "";
                string? value = envVar.Value?.ToString();

                if (key.Contains("_TO_") && decimal.TryParse(value, out decimal parsedValue))
                {
                    rates[key] = parsedValue;
                }
            }
        }
    }
}
