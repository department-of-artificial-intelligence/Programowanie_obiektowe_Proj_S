using BudgetSystem.DTO.Accounts;
using BudgetSystem.Model;

namespace BudgetSystem.Logic.Interfaces;

public interface IAccountService {
    List<AccountResult> GetAll();
    AccountResult Create(CreateAccountDto dto);
    void Transfer(TransferDto dto);
    decimal GetTotalBalance(Currency targetCurrency);
    void Delete(int accountId);
}
