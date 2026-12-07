using DomowyBudzet.Service.Abstractions;
using DomowyBudzet.Model.DataModels;

namespace DomowyBudzet.Tests;

public class BudgetManagerUnitTests {
    private readonly IBudgetManager _budgetManager;
    private readonly IBudgetStatistics _budgetStatistics;

    public BudgetManagerUnitTests(IBudgetManager budgetManager, IBudgetStatistics budgetStatistics) {
        _budgetManager = budgetManager;
        _budgetStatistics = budgetStatistics;
    }

    [Fact]
    public void BudgetManagerTests() {
        _budgetManager.AddTransaction(new Transaction(1, 500m, new Category(1, CategoryType.PayCheque), TransactionType.Income));
        _budgetManager.AddTransaction(new Transaction(2, 200m, new Category(2, CategoryType.PayCheque), TransactionType.Income));
        Console.WriteLine(_budgetManager.Balance);
    }
}