using BudgetSystem.Logic.Interfaces;
using BudgetSystem.Utils;

namespace BudgetSystem.UI.ConsoleApp.Views;

public class BudgetView : MenuView {
    private readonly IBudgetService _budgetService;

    public BudgetView(IBudgetService budgetService) {
        _budgetService = budgetService;
    }

    protected override string Title => "BUDŻET MIESIĘCZNY";

    protected override List<(string Key, string Label, Action Action)> Options => [
        ("1", "Stan budżetu", ShowStatus),
        ("2", "Ustaw limit budżetu", SetLimit),
        ("3", "Limity kategorii", ShowCategoryLimits),
    ];

    private void ShowStatus() {
        var (rok, miesiac) = ConsoleInput.ReadMonth();
        var status = _budgetService.GetStatus(rok, miesiac);
        if (status.IsExceeded)
            ConsoleInput.Error(status.ToString());
        else
            status.Print();
    }

    private void SetLimit() {
        var (rok, miesiac) = ConsoleInput.ReadMonth();
        decimal limit = ConsoleInput.ReadDecimal("Limit wydatków na miesiąc: ");
        var status = _budgetService.SetMonthlyLimit(rok, miesiac, limit);
        ConsoleInput.Success("Zapisano.");
        status.Print();
    }

    private void ShowCategoryLimits() {
        var (rok, miesiac) = ConsoleInput.ReadMonth();
        var statusy = _budgetService.GetCategoryLimitStatuses(rok, miesiac);
        if (statusy.Count == 0) {
            Console.WriteLine("Żadna kategoria nie ma ustawionego limitu.");
            return;
        }
        foreach (var s in statusy) {
            if (s.IsExceeded) ConsoleInput.Error(s.ToString());
            else if (s.PercentUsed >= 80) ConsoleInput.Warning(s.ToString());
            else s.Print();
        }
    }
}
