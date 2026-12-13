using Exchange.Model.DataModels;
using Exchange.Services;
using Microsoft.EntityFrameworkCore;


namespace Exchange.Tests;

public class ExchangeRateServiceTests {
    private static ExchangeRateService CreateService(TestDatabase db) {
        var eur = new Currency { Code = "EUR", Name = "Euro", Symbol = "€" };
        var usd = new Currency { Code = "USD", Name = "Dolar", Symbol = "$" };

        db.Context.Currencies.AddRange(eur, usd);
        db.Context.Rates.AddRange(
            new ExchangeRate { Id = 1, Currency = eur, BuyRate = 4.25m, SellRate = 4.35m, IsActive = false },
            new ExchangeRate { Id = 2, Currency = eur, BuyRate = 4.30m, SellRate = 4.40m, IsActive = true },
            new ExchangeRate { Id = 3, Currency = usd, BuyRate = 3.95m, SellRate = 4.05m, IsActive = true });
        db.Context.SaveChanges();

        return new ExchangeRateService(db.Context);
    }

    [Fact]
    public void GetActiveRate_ReturnsOnlyActiveRate() {
        using var db = new TestDatabase();
        var service = CreateService(db);

        Assert.Equal(4.30m, service.GetActiveRate("EUR").BuyRate);
    }

    [Fact]
    public void GetActiveRate_UnknownCurrency_Throws() {
        using var db = new TestDatabase();
        var service = CreateService(db);

        Assert.Throws<InvalidOperationException>(() => service.GetActiveRate("GBP"));
    }

    [Fact]
    public void SetRate_DeactivatesOldRateAndAddsNewOne() {
        using var db = new TestDatabase();
        var service = CreateService(db);

        var newRate = service.SetRate("EUR", 4.50m, 4.60m);

        var rates = db.Context.Rates.Include(r => r.Currency).ToList();
        Assert.Equal(4.50m, service.GetActiveRate("EUR").BuyRate);
        Assert.Equal(4, rates.Count);
        Assert.Equal(1, rates.Count(r => r.Currency.Code == "EUR" && r.IsActive));
        Assert.Equal(4, newRate.Id);
    }

    [Fact]
    public void SetRate_BuyAboveSell_Throws() {
        using var db = new TestDatabase();
        var service = CreateService(db);

        Assert.Throws<ArgumentException>(() => service.SetRate("EUR", 5m, 4m));
    }
}
