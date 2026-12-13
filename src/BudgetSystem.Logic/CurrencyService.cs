using BudgetSystem.Logic.Interfaces;
using BudgetSystem.Model;

namespace BudgetSystem.Logic;

public class CurrencyService : ICurrencyService {
    // stałe kursy względem złotówki (ile PLN kosztuje 1 jednostka waluty)
    private static readonly Dictionary<Currency, decimal> KursyPln = new() {
        [Currency.PLN] = 1.00m,
        [Currency.EUR] = 4.25m,
        [Currency.USD] = 3.95m,
        [Currency.GBP] = 4.95m,
    };

    public decimal GetRate(Currency sourceCurrency, Currency targetCurrency) =>
        KursyPln[sourceCurrency] / KursyPln[targetCurrency];

    public decimal ConvertCurrency(decimal amount, Currency sourceCurrency, Currency targetCurrency) {
        if (amount < 0)
            throw new ArgumentException("Kwota nie może być ujemna.");
        if (sourceCurrency == targetCurrency)
            return amount;
        return Math.Round(amount * GetRate(sourceCurrency, targetCurrency), 2);
    }

    public decimal ConvertCurrency(decimal amount, string sourceCurrency, string targetCurrency) =>
        ConvertCurrency(amount, ParseCurrency(sourceCurrency), ParseCurrency(targetCurrency));

    public Currency ParseCurrency(string code) {
        if (Enum.TryParse<Currency>(code?.Trim(), ignoreCase: true, out var waluta) && Enum.IsDefined(waluta))
            return waluta;
        throw new ArgumentException($"Nieobsługiwana waluta: '{code}'. Dostępne: {string.Join(", ", Enum.GetNames<Currency>())}.");
    }
}
