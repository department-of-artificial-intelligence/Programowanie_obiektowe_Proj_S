using Exchange.Model.DataModels;

namespace Exchange.Services.Interfaces;

public interface ICashRegisterService {
    decimal GetBalance(Branch branch, string currencyCode);

    void MoveCash(Branch branch,
        Currency currencyFromCustomer, decimal amountFromCustomer,
        Currency currencyToCustomer, decimal amountToCustomer);
}
