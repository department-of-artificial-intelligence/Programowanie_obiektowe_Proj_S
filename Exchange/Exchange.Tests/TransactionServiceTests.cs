using Exchange.DAL;
using Exchange.Model.DataModels;
using Exchange.Model.Enums;
using Exchange.Services.Interfaces;
using Exchange.Services;

namespace Exchange.Tests;

public class TransactionServiceTests {
    private static TransactionService CreateService(TestDatabase db, out Branch branch,
        decimal eurInCash = 5_000m, IExchangeRateProvider? rateProvider = null) {
        var pln = new Currency { Code = "PLN", Name = "Złoty", Symbol = "zł" };
        var eur = new Currency { Code = "EUR", Name = "Euro", Symbol = "€" };
        var usd = new Currency { Code = "USD", Name = "Dolar", Symbol = "$" };
        db.Context.Currencies.AddRange(pln, eur, usd);

        var network = new Network { Id = 1, Name = "Test", NIP = "1234567890" };
        db.Context.Networks.Add(network);

        branch = new Branch { Id = 1, Network = network };
        branch.CashRegister.Balances.Add(new CashBalance { Currency = pln, Amount = 50000m });
        branch.CashRegister.Balances.Add(new CashBalance { Currency = eur, Amount = eurInCash });
        branch.CashRegister.Balances.Add(new CashBalance { Currency = usd, Amount = 5000m });

        branch.Employees.Add(new Cashier {
            Id = 1,
            FirstName = "Anna",
            LastName = "Kowalska",
            Branch = branch
        });
        db.Context.Branches.Add(branch);

        db.Context.Rates.AddRange(
            new ExchangeRate { Id = 1, Currency = eur, BuyRate = 4.25m, SellRate = 4.35m, IsActive = true },
            new ExchangeRate { Id = 2, Currency = usd, BuyRate = 3.95m, SellRate = 4.05m, IsActive = true });
        db.Context.SaveChanges();

        return new TransactionService(db.Context,
            rateProvider ?? new ExchangeRateService(db.Context), new CashRegisterService());
    }

    private static decimal CashOf(Branch branch, string code) =>
        branch.CashRegister.Balances.Single(b => b.Currency.Code == code).Amount;

    private class FakeRateProvider(AppDbContext context) : IExchangeRateProvider {
        public ExchangeRate GetActiveRate(string currencyCode) =>
            new() {
                Currency = context.Currencies.Single(c => c.Code == currencyCode),
                BuyRate = 5m,
                SellRate = 6m,
                IsActive = true
            };
    }

    [Fact]
    public void SellCurrency_CalculatesValueAndUpdatesCash() {
        using var db = new TestDatabase();
        var service = CreateService(db, out var branch);

        var result = service.SellCurrency(1, 1, "EUR", 100m, null);

        Assert.Equal(TransactionType.Sell, result.Type);
        Assert.Equal(435m, result.ValueInPln);
        Assert.Equal(4900m, CashOf(branch, "EUR"));
        Assert.Equal(50435m, CashOf(branch, "PLN"));
        Assert.IsType<SellTransaction>(result);
    }

    [Fact]
    public void BuyCurrency_CalculatesValueAndUpdatesCash() {
        using var db = new TestDatabase();
        var service = CreateService(db, out var branch);

        var result = service.BuyCurrency(1, 1, "EUR", 100m, null);

        Assert.Equal(TransactionType.Buy, result.Type);
        Assert.Equal(425m, result.ValueInPln);
        Assert.Equal(5100m, CashOf(branch, "EUR"));
        Assert.Equal(49575m, CashOf(branch, "PLN"));
        Assert.IsType<BuyTransaction>(result);
    }

    [Fact]
    public void ExchangeCrossCurrency_ConvertsThroughPln() {
        using var db = new TestDatabase();
        var service = CreateService(db, out var branch);

        var result = service.ExchangeCrossCurrency(1, 1, "EUR", "USD", 200m, null);
        var cross = Assert.IsType<CrossExchangeTransaction>(result);

        Assert.Equal(TransactionType.CrossExchange, result.Type);
        Assert.Equal(209.88m, cross.CrossTargetAmount);
        Assert.Equal(850m, result.ValueInPln);
        Assert.Equal(5200m, CashOf(branch, "EUR"));
        Assert.Equal(4790.12m, CashOf(branch, "USD"));
        Assert.Equal(50000m, CashOf(branch, "PLN"));
    }

    [Fact]
    public void SellCurrency_NotEnoughCash_ThrowsAndLeavesCashUnchanged() {
        using var db = new TestDatabase();
        var service = CreateService(db, out var branch, eurInCash: 50m);

        Assert.Throws<InvalidOperationException>(() =>
            service.SellCurrency(1, 1, "EUR", 100m, null));

        Assert.Equal(50m, CashOf(branch, "EUR"));
        Assert.Equal(50000m, CashOf(branch, "PLN"));
        Assert.Empty(service.Transactions);
    }

    [Fact]
    public void BuyCurrency_NonPositiveAmount_Throws() {
        using var db = new TestDatabase();
        var service = CreateService(db, out _);

        Assert.Throws<ArgumentException>(() =>
            service.BuyCurrency(1, 1, "EUR", 0m, null));
    }

    [Fact]
    public void SellCurrency_UnknownCurrency_Throws() {
        using var db = new TestDatabase();
        var service = CreateService(db, out _);

        Assert.Throws<InvalidOperationException>(() =>
            service.SellCurrency(1, 1, "GBP", 10m, null));
    }

    [Fact]
    public void Transactions_GetConsecutiveIds() {
        using var db = new TestDatabase();
        var service = CreateService(db, out _);

        var first = service.SellCurrency(1, 1, "EUR", 10m, null);
        var second = service.BuyCurrency(1, 1, "EUR", 10m, null);

        Assert.Equal(1, first.Id);
        Assert.Equal(2, second.Id);
        Assert.Equal(2, service.Transactions.Count);
    }

    [Fact]
    public void SellCurrency_UsesRatesFromInjectedProvider() {
        using var db = new TestDatabase();
        var service = CreateService(db, out var branch, rateProvider: new FakeRateProvider(db.Context));

        var result = service.SellCurrency(1, 1, "EUR", 100m, null);

        Assert.Equal(600m, result.ValueInPln);
        Assert.Equal(6m, result.AppliedRate);
        Assert.Equal(50600m, CashOf(branch, "PLN"));
    }

    [Fact]
    public void SellCurrency_AboveCashierLimit_ThrowsAndChangesNothing() {
        using var db = new TestDatabase();
        var service = CreateService(db, out var branch);

        Assert.Throws<InvalidOperationException>(() =>
            service.SellCurrency(1, 1, "EUR", 3_000m, null));

        Assert.Equal(5_000m, CashOf(branch, "EUR"));
        Assert.Empty(service.Transactions);
    }

    [Fact]
    public void SellCurrency_BranchManagerHasHigherLimit_Succeeds() {
        using var db = new TestDatabase();
        var service = CreateService(db, out var branch);
        var manager = new BranchManager {
            Id = 2,
            FirstName = "Piotr",
            LastName = "Wiśniewski",
            Branch = branch
        };
        branch.Employees.Add(manager);
        db.Context.Employees.Add(manager);
        db.Context.SaveChanges();

        var result = service.SellCurrency(1, 2, "EUR", 3_000m, null);

        Assert.Equal(13_050m, result.ValueInPln);
        Assert.Equal(2_000m, CashOf(branch, "EUR"));
    }
}
