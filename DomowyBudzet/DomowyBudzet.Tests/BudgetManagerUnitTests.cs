using DomowyBudzet.Service.Abstractions;
using DomowyBudzet.DTO.DTOs;
using DomowyBudzet.Model.DataModels;

namespace DomowyBudzet.Tests;

public class BudgetManagerUnitTests {
    private readonly IBudgetManager _budgetManager;

    public BudgetManagerUnitTests(IBudgetManager budgetManager) {
        _budgetManager = budgetManager;
    }

    [Fact]
    public void BudgetManagerTests() {
        _budgetManager.AddTransaction(new TransactionAdd { Amount = 2, CategoryId = 4, Type = TransactionType.Expense });
        _budgetManager.UpdateTransaction(new TransactionUpdate { Amount = 230, Type = TransactionType.Expense, CategoryId = 2 }, 1);
    }
}