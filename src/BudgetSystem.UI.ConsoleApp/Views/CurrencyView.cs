using BudgetSystem.Logic.Interfaces;
using BudgetSystem.Model;

namespace BudgetSystem.UI.ConsoleApp.Views;

public class CurrencyView {
    private readonly ICurrencyService _currencyService;

    public CurrencyView(ICurrencyService currencyService) {
        _currencyService = currencyService;
    }

    public void Show() {
        ConsoleInput.Header("PRZELICZNIK WALUT");
        Console.WriteLine("Kursy (1 jednostka = PLN): " + string.Join(", ",
            Enum.GetValues<Currency>().Where(c => c != Currency.PLN)
                .Select(c => $"{c} {_currencyService.GetRate(c, Currency.PLN):N2}")));

        decimal kwota = ConsoleInput.ReadDecimal("Kwota: ");
        string z = ConsoleInput.ReadString("Z waluty: ");
        string na = ConsoleInput.ReadString("Na walutę: ");
        decimal wynik = _currencyService.ConvertCurrency(kwota, z, na);
        ConsoleInput.Success($"{kwota:N2} {z.ToUpper()} = {wynik:N2} {na.ToUpper()}");
    }
}
