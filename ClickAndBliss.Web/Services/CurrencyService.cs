namespace ClickAndBliss.Web.Services;

public class CurrencyService
{
    private readonly Dictionary<string, decimal> _exchangeRates = new()
    {
        { "RUB", 1.0m },
        { "USD", 0.011m },
        { "EUR", 0.010m },
        { "GBP", 0.0085m }
    };

    private readonly Dictionary<string, string> _currencySymbols = new()
    {
        { "RUB", "₽" },
        { "USD", "$" },
        { "EUR", "€" },
        { "GBP", "£" }
    };

    public string CurrentCurrency { get; private set; } = "RUB";

    public event Action? OnCurrencyChanged;

    public void SetCurrency(string currency)
    {
        if (_exchangeRates.ContainsKey(currency))
        {
            CurrentCurrency = currency;
            OnCurrencyChanged?.Invoke();
        }
    }

    public decimal ConvertCurrency(decimal amount, string fromCurrency, string toCurrency)
    {
        if (fromCurrency == toCurrency) return amount;

        if (_exchangeRates.TryGetValue(fromCurrency, out var fromRate) &&
            _exchangeRates.TryGetValue(toCurrency, out var toRate))
        {
            return amount * (toRate / fromRate);
        }

        return amount;
    }

    public decimal ConvertToCurrentCurrency(decimal amount, string fromCurrency)
    {
        return ConvertCurrency(amount, fromCurrency, CurrentCurrency);
    }

    public string GetCurrencySymbol(string currency)
    {
        return _currencySymbols.TryGetValue(currency, out var symbol) ? symbol : currency;
    }

    public string GetCurrentCurrencySymbol()
    {
        return GetCurrencySymbol(CurrentCurrency);
    }

    public IEnumerable<string> GetAvailableCurrencies()
    {
        return _exchangeRates.Keys;
    }

    public string FormatPrice(decimal price, string currency)
    {
        var convertedPrice = ConvertToCurrentCurrency(price, currency);
        var symbol = GetCurrentCurrencySymbol();
        
        return $"{symbol}{convertedPrice:F2}";
    }
}
