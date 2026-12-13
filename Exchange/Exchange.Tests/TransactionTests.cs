using Exchange.Model.DataModels;
using Exchange.Model.Enums;

namespace Exchange.Tests;

public class TransactionTests {
    private static readonly Currency Eur = new() { Code = "EUR", Name = "Euro", Symbol = "€" };
    private static readonly Currency Usd = new() { Code = "USD", Name = "Dolar", Symbol = "$" };

    private static List<Transaction> CreateTransactions() => new()
    {
        new BuyTransaction { ForeignCurrency = Eur, ForeignAmount = 100m },
        new SellTransaction { ForeignCurrency = Eur, ForeignAmount = 50m },
        new CrossExchangeTransaction
        {
            ForeignCurrency = Eur, ForeignAmount = 200m,
            CrossTargetCurrency = Usd, CrossTargetAmount = 210m
        }
    };

    [Fact]
    public void Type_IsDeterminedByClass() {
        var transactions = CreateTransactions();

        Assert.Equal(TransactionType.Buy, transactions[0].Type);
        Assert.Equal(TransactionType.Sell, transactions[1].Type);
        Assert.Equal(TransactionType.CrossExchange, transactions[2].Type);
    }

    [Fact]
    public void Describe_ReturnsDescriptionOfActualClass() {
        var transactions = CreateTransactions();

        Assert.Equal("Zakup 100 EUR", transactions[0].Describe());
        Assert.Equal("Sprzedaż 50 EUR", transactions[1].Describe());
        Assert.Equal("Wymiana 200 EUR na 210 USD", transactions[2].Describe());
    }
}