using DomowyBudzet.DTO.DTOs;
using DomowyBudzet.Model.DataModels;

namespace DomowyBudzet.Service.Abstractions;

public interface IBudgetManager {
    decimal Balance { get; }
    IEnumerable<Transaction> Transactions { get; }
    bool AddTransaction(AddTransactionDto transaction);
    string GetBalance();
    string GetTransactionHistory();
}