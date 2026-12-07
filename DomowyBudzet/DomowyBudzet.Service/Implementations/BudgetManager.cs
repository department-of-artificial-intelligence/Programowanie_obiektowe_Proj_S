using DomowyBudzet.DTO.DTOs;
using DomowyBudzet.Model.DataModels;
using DomowyBudzet.Service.Abstractions;
using DomowyBudzet.Utils;

namespace DomowyBudzet.Service.Implementations;

public class BudgetManager : IBudgetManager {
    public decimal Balance { get; private set; }
    private List<Transaction> _transactions;

    public IEnumerable<Transaction> Transactions {
        get { return _transactions; }
    }

    public BudgetManager() {
        Balance = 0m;
        _transactions = [];
    }
    public BudgetManager(List<Transaction> transactions) {
        ArgumentNullException.ThrowIfNull(transactions, "List of transactions has to be initialized (can't be null)");

        _transactions = [.. transactions];
        Balance = transactions.Where(x => x.Type == TransactionType.Income).Sum(x => x.Amount) - transactions.Where(x => x.Type == TransactionType.Expense).Sum(x => x.Amount);
    }

    public bool AddTransaction(AddTransactionDto transaction)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(transaction, "Transaction has to be initialized (can't be null)");

            Balance += transaction.GetSignedAmount();
            _transactions.Add(transaction);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
    public string GetBalance() { return $"{Balance:C}"; }
    public string GetTransactionHistory() { return "Transactions:\n" + string.Join("\n", Transactions); }
}
