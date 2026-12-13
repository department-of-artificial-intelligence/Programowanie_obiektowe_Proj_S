using Exchange.Model.DataModels;
using Exchange.Services;
using Exchange.Services.Interfaces;

namespace Exchange.Tests;

public class StatisticsServiceTests {
    private static readonly DateTime Day = new(2026, 12, 8);

    private class FakeHistory : ITransactionHistory {
        public List<Transaction> Items { get; } = new();
        public IReadOnlyList<Transaction> Transactions => Items;
    }

    private static StatisticsService CreateService(out FakeHistory history) {
        var branch1 = new Branch { Id = 1 };
        var branch2 = new Branch { Id = 2 };
        var eur = new Currency { Code = "EUR" };
        var usd = new Currency { Code = "USD" };

        history = new FakeHistory();
        history.Items.Add(new BuyTransaction { Id = 1, Branch = branch1, ForeignCurrency = eur, ValueInPln = 100m, Date = Day.AddHours(10) });
        history.Items.Add(new SellTransaction { Id = 2, Branch = branch1, ForeignCurrency = eur, ValueInPln = 200m, Date = Day.AddHours(11) });
        history.Items.Add(new CrossExchangeTransaction { Id = 3, Branch = branch1, ForeignCurrency = eur, CrossTargetCurrency = usd, ValueInPln = 300m, Date = Day.AddHours(12) });
        history.Items.Add(new BuyTransaction { Id = 4, Branch = branch1, ForeignCurrency = eur, ValueInPln = 400m, Date = Day.AddHours(13) });
        history.Items.Add(new BuyTransaction { Id = 5, Branch = branch2, ForeignCurrency = eur, ValueInPln = 999m, Date = Day.AddHours(10) });
        history.Items.Add(new BuyTransaction { Id = 6, Branch = branch1, ForeignCurrency = eur, ValueInPln = 50m, Date = Day.AddDays(-1) });

        return new StatisticsService(history);
    }

    [Fact]
    public void CountTransactions_CountsOnlyGivenBranchAndDay() {
        var service = CreateService(out _);

        Assert.Equal(4, service.CountTransactions(1, Day));
        Assert.Equal(1, service.CountTransactions(2, Day));
    }

    [Fact]
    public void TotalValue_SumsValuesFromGivenDay() {
        var service = CreateService(out _);

        Assert.Equal(1_000m, service.TotalValue(1, Day));
    }

    [Fact]
    public void AverageValue_ReturnsAverage() {
        var service = CreateService(out _);

        Assert.Equal(250m, service.AverageValue(1, Day));
    }

    [Fact]
    public void AverageValue_NoTransactions_ReturnsZero() {
        var service = CreateService(out _);

        Assert.Equal(0m, service.AverageValue(1, Day.AddDays(10)));
    }

    [Fact]
    public void LargestTransaction_ReturnsTransactionWithHighestValue() {
        var service = CreateService(out _);

        var largest = service.LargestTransaction(1, Day);

        Assert.Equal(4, largest!.Id);
    }

    [Fact]
    public void LargestTransaction_NoTransactions_ReturnsNull() {
        var service = CreateService(out _);

        Assert.Null(service.LargestTransaction(1, Day.AddDays(10)));
    }

    [Fact]
    public void CountOfType_CountsOnlyGivenClass() {
        var service = CreateService(out _);

        Assert.Equal(2, service.CountOfType<BuyTransaction>(1, Day));
        Assert.Equal(1, service.CountOfType<SellTransaction>(1, Day));
        Assert.Equal(1, service.CountOfType<CrossExchangeTransaction>(1, Day));
    }

    [Fact]
    public void TotalOfType_SumsOnlyGivenClass() {
        var service = CreateService(out _);

        Assert.Equal(500m, service.TotalOfType<BuyTransaction>(1, Day));
        Assert.Equal(300m, service.TotalOfType<CrossExchangeTransaction>(1, Day));
    }

    [Fact]
    public void LastTransactions_ReturnsNewestFirstAndRespectsCount() {
        var service = CreateService(out _);

        var last = service.LatestTransactions(1, 3);

        Assert.Equal(new[] { 4, 3, 2 }, last.Select(t => t.Id).ToArray());
    }
}