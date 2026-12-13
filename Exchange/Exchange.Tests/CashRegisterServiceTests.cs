using Exchange.Model.DataModels;
using Exchange.Services;


namespace Exchange.Tests;

public class CashRegisterServiceTests {
    private static readonly Currency Pln = new() { Code = "PLN", Name = "Złoty", Symbol = "zł" };
    private static readonly Currency Eur = new() { Code = "EUR", Name = "Euro", Symbol = "€" };
    private static readonly Currency Usd = new() { Code = "USD", Name = "Dolar", Symbol = "$" };

    private static Branch CreateBranch() {
        var branch = new Branch { Id = 1 };
        branch.CashRegister.Balances.Add(new CashBalance { Currency = Pln, Amount = 1_000m });
        branch.CashRegister.Balances.Add(new CashBalance { Currency = Eur, Amount = 200m });
        return branch;
    }

    [Fact]
    public void GetBalance_ReturnsAmountOfGivenCurrency() {
        var service = new CashRegisterService();
        var branch = CreateBranch();

        Assert.Equal(200m, service.GetBalance(branch, "EUR"));
    }

    [Fact]
    public void GetBalance_MissingCurrency_ReturnsZeroAndDoesNotCreateBalance() {
        var service = new CashRegisterService();
        var branch = CreateBranch();

        Assert.Equal(0m, service.GetBalance(branch, "USD"));
        Assert.Equal(2, branch.CashRegister.Balances.Count);
    }

    [Fact]
    public void MoveCash_UpdatesBothBalances() {
        var service = new CashRegisterService();
        var branch = CreateBranch();

        service.MoveCash(branch, Eur, 100m, Pln, 425m);

        Assert.Equal(300m, service.GetBalance(branch, "EUR"));
        Assert.Equal(575m, service.GetBalance(branch, "PLN"));
    }

    [Fact]
    public void MoveCash_NotEnoughCash_ThrowsAndChangesNothing() {
        var service = new CashRegisterService();
        var branch = CreateBranch();

        Assert.Throws<InvalidOperationException>(() =>
            service.MoveCash(branch, Eur, 100m, Pln, 5_000m));

        Assert.Equal(200m, service.GetBalance(branch, "EUR"));
        Assert.Equal(1_000m, service.GetBalance(branch, "PLN"));
    }

    [Fact]
    public void MoveCash_CurrencyWithoutBalance_CreatesBalance() {
        var service = new CashRegisterService();
        var branch = CreateBranch();

        service.MoveCash(branch, Usd, 50m, Pln, 200m);

        Assert.Equal(50m, service.GetBalance(branch, "USD"));
        Assert.Equal(3, branch.CashRegister.Balances.Count);
    }
}