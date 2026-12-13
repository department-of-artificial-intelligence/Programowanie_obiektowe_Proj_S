using BudgetSystem.Model;

namespace BudgetSystem.Tests;

public class ExpenseTests {
    private static Expense Cykliczny(DateTime data) =>
        new(new Account("Test", 0m), new Category("Rachunki"), 100m, data, "Czynsz", isRecurring: true);

    [Fact]
    public void NextOccurrence_NieCykliczny_Null() {
        var wydatek = new Expense(new Account("Test", 0m), new Category("X"), 10m, new DateTime(2026, 1, 5), "");
        Assert.Null(wydatek.NextOccurrence(new DateTime(2026, 3, 1)));
    }

    [Fact]
    public void NextOccurrence_TenSamMiesiac() {
        var wydatek = Cykliczny(new DateTime(2026, 1, 10));
        Assert.Equal(new DateTime(2026, 3, 10), wydatek.NextOccurrence(new DateTime(2026, 3, 4)));
    }

    [Fact]
    public void NextOccurrence_PoTerminie_NastepnyMiesiac() {
        var wydatek = Cykliczny(new DateTime(2026, 1, 10));
        Assert.Equal(new DateTime(2026, 4, 10), wydatek.NextOccurrence(new DateTime(2026, 3, 11)));
    }

    [Fact]
    public void NextOccurrence_31Dzien_KrotszyMiesiac() {
        var wydatek = Cykliczny(new DateTime(2026, 1, 31));
        Assert.Equal(new DateTime(2026, 2, 28), wydatek.NextOccurrence(new DateTime(2026, 2, 1)));
    }

    [Fact]
    public void NextOccurrence_WDniuDodania_NastepnyMiesiac() {
        var wydatek = Cykliczny(new DateTime(2026, 5, 20));
        Assert.Equal(new DateTime(2026, 6, 20), wydatek.NextOccurrence(new DateTime(2026, 5, 20)));
    }
}
