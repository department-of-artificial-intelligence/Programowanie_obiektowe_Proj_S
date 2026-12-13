using Exchange.Model.DataModels;
using Exchange.Services.Interfaces;

namespace Exchange.Services;

public class CashRegisterService : ICashRegisterService {
    public decimal GetBalance(Branch branch, string currencyCode) =>
        branch.CashRegister.Balances.SingleOrDefault(b => b.Currency.Code == currencyCode)?.Amount ?? 0m;

    public void MoveCash(Branch branch,
        Currency currencyFromCustomer, decimal amountFromCustomer,
        Currency currencyToCustomer, decimal amountToCustomer) {

        decimal available = GetBalance(branch, currencyToCustomer.Code);

        if (available < amountToCustomer)
            throw new InvalidOperationException($"Brak środków w kasie. Potrzeba {amountToCustomer} {currencyToCustomer.Code}, a w kasie jest {available} {currencyToCustomer.Code}");

        AddToBalance(branch, currencyFromCustomer, amountFromCustomer);
        AddToBalance(branch, currencyToCustomer, -amountToCustomer);
    }

    private static void AddToBalance(Branch branch, Currency currency, decimal delta) {
        var balance = branch.CashRegister.Balances.SingleOrDefault(b => b.Currency.Code == currency.Code);

        if (balance is null) {
            balance = new CashBalance { Currency = currency };
            branch.CashRegister.Balances.Add(balance);
        }

        balance.Amount += delta;
    }
}
