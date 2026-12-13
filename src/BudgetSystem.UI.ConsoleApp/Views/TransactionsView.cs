using BudgetSystem.DTO.Transactions;
using BudgetSystem.Logic.Interfaces;
using BudgetSystem.Model;
using BudgetSystem.Utils;

namespace BudgetSystem.UI.ConsoleApp.Views;

public class TransactionsView : MenuView {
    private readonly ITransactionService _transactionService;
    private readonly IAccountService _accountService;
    private readonly ICategoryService _categoryService;
    private readonly INotificationService _notificationService;

    public TransactionsView(ITransactionService transactionService, IAccountService accountService,
            ICategoryService categoryService, INotificationService notificationService) {
        _transactionService = transactionService;
        _accountService = accountService;
        _categoryService = categoryService;
        _notificationService = notificationService;
    }

    protected override string Title => "TRANSAKCJE";

    protected override List<(string Key, string Label, Action Action)> Options => [
        ("1", "Dodaj wydatek", AddExpense),
        ("2", "Dodaj przychód", AddIncome),
        ("3", "Transakcje z miesiąca", ShowMonth),
        ("4", "Wszystkie transakcje", () => _transactionService.GetAll().Print()),
        ("5", "Filtruj transakcje", Filter),
        ("6", "Wydatki cykliczne", () => _transactionService.GetRecurringExpenses().Print()),
        ("7", "Usuń transakcję", Delete),
    ];

    private void AddExpense() {
        _accountService.GetAll().Print();
        var dto = new CreateExpenseDto { AccountId = ConsoleInput.ReadInt("ID konta: ") };

        _categoryService.GetAll().Print();
        dto.CategoryId = ConsoleInput.ReadInt("ID kategorii: ");
        dto.Amount = ConsoleInput.ReadDecimal("Kwota: ");
        dto.Date = ConsoleInput.ReadDate("Data", DateTime.Today);
        dto.Description = ConsoleInput.ReadString("Opis: ", allowEmpty: true);
        dto.IsRecurring = ConsoleInput.ReadYesNo("Wydatek cykliczny (co miesiąc)?");

        var wynik = _transactionService.AddExpense(dto);
        ConsoleInput.Success($"Dodano: {wynik}");
        ShowBudgetWarnings();
    }

    private void AddIncome() {
        _accountService.GetAll().Print();
        var dto = new CreateIncomeDto {
            AccountId = ConsoleInput.ReadInt("ID konta: "),
            Amount = ConsoleInput.ReadDecimal("Kwota: "),
            Date = ConsoleInput.ReadDate("Data", DateTime.Today),
            Source = ConsoleInput.ReadString("Źródło (np. Wynagrodzenie): "),
            Description = ConsoleInput.ReadString("Opis: ", allowEmpty: true)
        };

        var wynik = _transactionService.AddIncome(dto);
        ConsoleInput.Success($"Dodano: {wynik}");
    }

    private void ShowMonth() {
        var (rok, miesiac) = ConsoleInput.ReadMonth();
        _transactionService.GetForMonth(rok, miesiac).Print();
    }

    private void Filter() {
        Console.WriteLine(" 1. Po koncie\n 2. Po kategorii\n 3. Zakres dat\n 4. Kwota powyżej\n 5. Szukaj w opisie");
        switch (ConsoleInput.ReadString("Filtr: ")) {
            case "1":
                _accountService.GetAll().Print();
                int kontoId = ConsoleInput.ReadInt("ID konta: ");
                _transactionService.GetWhere(t => t.AccountId == kontoId).Print();
                break;
            case "2":
                _categoryService.GetAll().Print();
                int kategoriaId = ConsoleInput.ReadInt("ID kategorii: ");
                _transactionService.GetWhere(t => t is Expense && ((Expense)t).CategoryId == kategoriaId).Print();
                break;
            case "3":
                var od = ConsoleInput.ReadDate("Od", DateTime.Today.AddMonths(-1));
                var doDaty = ConsoleInput.ReadDate("Do", DateTime.Today).AddDays(1);
                _transactionService.GetWhere(t => t.Date >= od && t.Date < doDaty).Print();
                break;
            case "4":
                decimal min = ConsoleInput.ReadDecimal("Minimalna kwota: ");
                _transactionService.GetWhere(t => t.Amount >= min).Print();
                break;
            case "5":
                string fraza = ConsoleInput.ReadString("Szukana fraza: ");
                _transactionService.GetWhere(t => t.Description.Contains(fraza)).Print();
                break;
            default:
                ConsoleInput.Error("NIEZNANY FILTR.");
                break;
        }
    }

    private void Delete() {
        int id = ConsoleInput.ReadInt("ID transakcji do usunięcia: ");
        _transactionService.Delete(id);
        ConsoleInput.Success("Transakcja usunięta, saldo konta skorygowane.");
    }

    // po dodaniu wydatku od razu informujemy o przekroczeniach
    private void ShowBudgetWarnings() {
        foreach (var n in _notificationService.GetNotifications(DateTime.Today)
                     .Where(n => n.Level != DTO.Notifications.NotificationLevel.Info))
            NotificationsView.PrintNotification(n);
    }
}
