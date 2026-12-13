using BudgetSystem.DTO.SavingsGoals;
using BudgetSystem.Logic.Interfaces;
using BudgetSystem.Utils;

namespace BudgetSystem.UI.ConsoleApp.Views;

public class SavingsGoalsView : MenuView {
    private readonly ISavingsGoalService _savingsGoalService;
    private readonly IAccountService _accountService;

    public SavingsGoalsView(ISavingsGoalService savingsGoalService, IAccountService accountService) {
        _savingsGoalService = savingsGoalService;
        _accountService = accountService;
    }

    protected override string Title => "CELE OSZCZĘDNOŚCIOWE";

    protected override List<(string Key, string Label, Action Action)> Options => [
        ("1", "Lista celów", () => _savingsGoalService.GetAll().Print()),
        ("2", "Dodaj cel", Create),
        ("3", "Wpłać na cel", AddFunds),
        ("4", "Usuń cel", Delete),
    ];

    private void Create() {
        var dto = new CreateSavingsGoalDto {
            Name = ConsoleInput.ReadString("Nazwa celu: "),
            TargetAmount = ConsoleInput.ReadDecimal("Kwota docelowa (PLN): "),
            Deadline = ConsoleInput.ReadOptionalDate("Termin (dd.MM.rrrr, puste = brak): ")
        };
        var wynik = _savingsGoalService.Create(dto);
        ConsoleInput.Success($"Dodano: {wynik}");
    }

    private void AddFunds() {
        _savingsGoalService.GetAll().Print();
        int celId = ConsoleInput.ReadInt("ID celu: ");
        _accountService.GetAll().Print();
        int kontoId = ConsoleInput.ReadInt("Z konta (ID): ");
        decimal kwota = ConsoleInput.ReadDecimal("Kwota (w walucie konta): ");

        var wynik = _savingsGoalService.AddFunds(celId, kontoId, kwota);
        ConsoleInput.Success($"Wpłacono. {wynik}");
        if (wynik.IsCompleted)
            ConsoleInput.Success($"Gratulacje! Cel '{wynik.Name}' został osiągnięty!");
    }

    private void Delete() {
        _savingsGoalService.GetAll().Print();
        int id = ConsoleInput.ReadInt("ID celu do usunięcia: ");
        _savingsGoalService.Delete(id);
        ConsoleInput.Success("Cel usunięty.");
    }
}
