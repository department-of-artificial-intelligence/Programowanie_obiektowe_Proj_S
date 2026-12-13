using BudgetSystem.Logic.Interfaces;
using BudgetSystem.Model;

namespace BudgetSystem.Tests;

public class CurrencyServiceTests {
    private readonly ICurrencyService _currencyService;

    public CurrencyServiceTests(ICurrencyService currencyService) {
        _currencyService = currencyService;
    }

    [Fact]
    public void ConvertCurrency_TaSamaWaluta_BezZmian() {
        Assert.Equal(123.45m, _currencyService.ConvertCurrency(123.45m, Currency.PLN, Currency.PLN));
    }

    [Fact]
    public void ConvertCurrency_EurNaPln() {
        Assert.Equal(425m, _currencyService.ConvertCurrency(100m, Currency.EUR, Currency.PLN));
    }

    [Fact]
    public void ConvertCurrency_PlnNaEur_Zaokraglenie() {
        Assert.Equal(23.53m, _currencyService.ConvertCurrency(100m, Currency.PLN, Currency.EUR));
    }

    [Fact]
    public void ConvertCurrency_KodyTekstowe_BezWzgleduNaWielkoscLiter() {
        Assert.Equal(395m, _currencyService.ConvertCurrency(100m, "usd", "PLN"));
    }

    [Fact]
    public void ConvertCurrency_NieznanaWaluta_Wyjatek() {
        Assert.Throws<ArgumentException>(() => _currencyService.ConvertCurrency(10m, "XYZ", "PLN"));
    }

    [Fact]
    public void ConvertCurrency_UjemnaKwota_Wyjatek() {
        Assert.Throws<ArgumentException>(() => _currencyService.ConvertCurrency(-1m, Currency.PLN, Currency.EUR));
    }
}
