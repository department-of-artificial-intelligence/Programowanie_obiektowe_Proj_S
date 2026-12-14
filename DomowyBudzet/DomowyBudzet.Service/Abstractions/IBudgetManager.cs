using DomowyBudzet.DTO.DTOs;
using DomowyBudzet.DTO.Results;

namespace DomowyBudzet.Service.Abstractions;

public interface IBudgetManager {
    decimal GetBalance();
    IList<TransactionResult> GetAllTransactions();
    IList<CategoryResult> GetAllCategories();
    TransactionResult? GetTransactionById(int id);
    void AddTransaction(TransactionAdd transaction);
    void UpdateTransaction(TransactionUpdate transaction, int id);
    void DeleteTransaction(int id);
}