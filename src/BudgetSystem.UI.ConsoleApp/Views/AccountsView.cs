using BudgetSystem.DTO.Accounts;
using BudgetSystem.Logic.Interfaces;
using BudgetSystem.Model;
using BudgetSystem.Utils;

namespace BudgetSystem.UI.ConsoleApp.Views;

public class AccountsView : MenuView {
    private readonly IAccountService _accountService;

    public AccountsView(IAccountService accountService) {
        _accountService = accountService;
    }

    protected override string Title => "KONTA";

    protected override List<(string Key, string Label, Action Action)> Options => [
        ("1", "Lista kont", ShowAll),
        ("2", "Dodaj konto", Create),
        ("3", "Przelew między kontami", Transfer),
        ("4", "Usuń konto", Delete),
    ];

    private void ShowAll() {
        _accountService.GetAll().Print();
        Console.WriteLine($"Łączne saldo: {_accountService.GetTotalBalance(Currency.PLN).ToMoney()}");
    }

    private void Create() {
        var dto = new CreateAccountDto {
            Name = ConsoleInput.ReadString("Nazwa konta: "),
            InitialBalance = ConsoleInput.ReadDecimal("Saldo początkowe: ", mustBePositive: false),
        };
        string waluta = ConsoleInput.ReadString($"Waluta ({string.Join("/", Enum.GetNames<Currency>())}) [PLN]: ", allowEmpty: true);
        dto.Currency = waluta.Length == 0 ? "PLN" : waluta;

        var wynik = _accountService.Create(dto);
        ConsoleInput.Success($"Dodano: {wynik}");
    }

    private void Transfer() {
        _accountService.GetAll().Print();
        var dto = new TransferDto {
            FromAccountId = ConsoleInput.ReadInt("Z konta (ID): "),
            ToAccountId = ConsoleInput.ReadInt("Na konto (ID): "),
            Amount = ConsoleInput.ReadDecimal("Kwota (w walucie konta źródłowego): ")
        };
        _accountService.Transfer(dto);
        ConsoleInput.Success("Przelew wykonany.");
        _accountService.GetAll().Print();
    }

    private void Delete() {
        _accountService.GetAll().Print();
        int id = ConsoleInput.ReadInt("ID konta do usunięcia: ");
        if (!ConsoleInput.ReadYesNo("Usunięcie konta usunie też wszystkie jego transakcje. Kontynuować?"))
            return;
        _accountService.Delete(id);
        ConsoleInput.Success("Konto usunięte.");
    }
}
