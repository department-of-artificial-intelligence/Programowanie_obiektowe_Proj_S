using Microsoft.EntityFrameworkCore;
using BudgetSystem.DAL;
using BudgetSystem.DTO.Notifications;
using BudgetSystem.Logic.Interfaces;
using BudgetSystem.Model;

namespace BudgetSystem.Logic;

public class NotificationService : INotificationService {
    public const int DniPrzypomnienia = 7;
    public const decimal ProgOstrzezenia = 80m;

    private readonly ApplicationDbContext _context;
    private readonly IBudgetService _budgetService;

    public NotificationService(ApplicationDbContext context, IBudgetService budgetService) {
        _context = context;
        _budgetService = budgetService;
    }

    // przypomnienie o zbliżającej się płatności cyklicznej (null = jeszcze za wcześnie)
    public NotificationResult? SendReminder(Expense recurringExpense, DateTime today) {
        var termin = recurringExpense.NextOccurrence(today);
        if (termin is null)
            return null;

        int dni = (termin.Value - today.Date).Days;
        if (dni > DniPrzypomnienia)
            return null;

        string kiedy = dni switch {
            0 => "DZIŚ",
            1 => "jutro",
            _ => $"za {dni} dni"
        };
        string nazwa = string.IsNullOrWhiteSpace(recurringExpense.Description)
            ? recurringExpense.Category?.Name ?? "wydatek cykliczny"
            : recurringExpense.Description;

        return new NotificationResult {
            Level = dni <= 1 ? NotificationLevel.Warning : NotificationLevel.Info,
            Message = $"Płatność cykliczna '{nazwa}' ({recurringExpense.Amount:N2}) {kiedy} - {termin:dd.MM.yyyy}."
        };
    }

    public List<NotificationResult> GetNotifications(DateTime today) {
        var wynik = new List<NotificationResult>();

        // 1. przypomnienia o wydatkach cyklicznych
        var cykliczne = _context.Expenses
            .AsNoTracking()
            .Include(e => e.Category)
            .Where(e => e.IsRecurring)
            .ToList();
        wynik.AddRange(cykliczne
            .Select(e => SendReminder(e, today))
            .OfType<NotificationResult>());

        // 2. budżet miesięczny
        var budzet = _budgetService.GetStatus(today.Year, today.Month);
        if (budzet.IsExceeded)
            wynik.Add(Alert($"Przekroczono budżet miesięczny o {-budzet.Remaining:N2} zł!"));
        else if (budzet.PercentUsed >= ProgOstrzezenia)
            wynik.Add(Warning($"Wykorzystano {budzet.PercentUsed}% budżetu miesięcznego (zostało {budzet.Remaining:N2} zł)."));

        // 3. limity kategorii
        foreach (var k in _budgetService.GetCategoryLimitStatuses(today.Year, today.Month)) {
            if (k.IsExceeded)
                wynik.Add(Alert($"Kategoria '{k.Category}' przekroczyła limit: {k.Spent:N2} / {k.Limit:N2} zł."));
            else if (k.PercentUsed >= ProgOstrzezenia)
                wynik.Add(Warning($"Kategoria '{k.Category}' wykorzystała {k.PercentUsed}% limitu."));
        }

        // 4. konta na minusie
        foreach (var konto in _context.Accounts.AsNoTracking().Where(a => a.Balance < 0).ToList())
            wynik.Add(Alert($"Konto '{konto.Name}' ma ujemne saldo: {konto.Balance:N2} {konto.Currency}."));

        // 5. cele oszczędnościowe po terminie
        var cele = _context.SavingsGoals.AsNoTracking().Where(s => s.Deadline != null && s.Deadline < today.Date).ToList();
        foreach (var cel in cele.Where(c => !c.IsCompleted))
            wynik.Add(Warning($"Minął termin celu '{cel.Name}' - brakuje {cel.Remaining:N2} zł."));

        return wynik.OrderByDescending(n => n.Level).ToList();
    }

    private static NotificationResult Alert(string msg) => new() { Level = NotificationLevel.Alert, Message = msg };
    private static NotificationResult Warning(string msg) => new() { Level = NotificationLevel.Warning, Message = msg };
}
