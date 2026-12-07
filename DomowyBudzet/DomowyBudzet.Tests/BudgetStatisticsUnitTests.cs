using DomowyBudzet.Service.Abstractions;
using DomowyBudzet.Model.DataModels;

namespace DomowyBudzet.Tests;

public class BudgetStatisticsUnitTests {
    private readonly IBudgetManager _budgetManager;
    private readonly IBudgetStatistics _budgetStatistics;

    public BudgetStatisticsUnitTests(IBudgetManager budgetManager, IBudgetStatistics budgetStatistics) {
        _budgetManager = budgetManager;
        _budgetStatistics = budgetStatistics;
    }

    [Fact]
    public void BudgetStatisticsTests() {
        _budgetManager.AddTransaction(new Transaction(1, 500m, new Category(1, CategoryType.PayCheque), TransactionType.Income));
        _budgetManager.AddTransaction(new Transaction(2, 200m, new Category(2, CategoryType.PayCheque), TransactionType.Income));

        decimal sum = _budgetStatistics.SumByType(TransactionType.Income);
        Assert.Equal(700m, sum);
        //Assert.Null(_budgetManager);
    }
}
