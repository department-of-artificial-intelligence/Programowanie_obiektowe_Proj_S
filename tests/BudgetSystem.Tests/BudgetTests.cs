using BudgetSystem.DTO.Budgets;
using BudgetSystem.Model;

namespace BudgetSystem.Tests;

public class BudgetTests {
    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void Budget_NiepoprawnyMiesiac_Wyjatek(int miesiac) {
        Assert.Throws<ArgumentException>(() => new Budget(2026, miesiac, 1000m));
    }

    [Fact]
    public void BudgetStatus_Przekroczony() {
        var status = new BudgetStatusResult { Year = 2026, Month = 1, Limit = 1000m, Spent = 1250m };
        Assert.True(status.IsExceeded);
        Assert.Equal(125m, status.PercentUsed);
        Assert.Equal(-250m, status.Remaining);
    }

    [Fact]
    public void BudgetStatus_BezLimitu() {
        var status = new BudgetStatusResult { Year = 2026, Month = 1, Limit = null, Spent = 500m };
        Assert.False(status.IsExceeded);
        Assert.Null(status.PercentUsed);
    }
}
