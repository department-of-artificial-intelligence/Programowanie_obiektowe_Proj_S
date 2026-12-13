using BudgetSystem.Model;

namespace BudgetSystem.Logic.Interfaces;

public interface ICurrencyService {
    decimal ConvertCurrency(decimal amount, Currency sourceCurrency, Currency targetCurrency);
    decimal ConvertCurrency(decimal amount, string sourceCurrency, string targetCurrency);
    decimal GetRate(Currency sourceCurrency, Currency targetCurrency);
    Currency ParseCurrency(string code);
}
