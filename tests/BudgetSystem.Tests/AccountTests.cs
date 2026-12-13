using BudgetSystem.Model;

namespace BudgetSystem.Tests;

public class AccountTests {
    private static readonly Category Kategoria = new("Test");

    [Fact]
    public void Apply_Wydatek_ZmniejszaSaldo() {
        var konto = new Account("Test", 1000m);
        konto.Apply(new Expense(konto, Kategoria, 250m, DateTime.Today, "zakupy"));
        Assert.Equal(750m, konto.Balance);
    }

    [Fact]
    public void Apply_Przychod_ZwiekszaSaldo() {
        var konto = new Account("Test", 1000m);
        konto.Apply(new Income(konto, 500m, DateTime.Today, "Pensja"));
        Assert.Equal(1500m, konto.Balance);
    }

    [Fact]
    public void Revert_CofaTransakcje() {
        var konto = new Account("Test", 1000m);
        var wydatek = new Expense(konto, Kategoria, 300m, DateTime.Today, "");
        konto.Apply(wydatek);
        konto.Revert(wydatek);
        Assert.Equal(1000m, konto.Balance);
    }

    [Fact]
    public void Withdraw_BrakSrodkow_Wyjatek() {
        var konto = new Account("Test", 100m);
        Assert.Throws<InvalidOperationException>(() => konto.Withdraw(100.01m));
    }

    [Fact]
    public void Transakcja_KwotaZero_Wyjatek() {
        var konto = new Account("Test", 100m);
        Assert.Throws<ArgumentException>(() => new Expense(konto, Kategoria, 0m, DateTime.Today, ""));
    }
}
