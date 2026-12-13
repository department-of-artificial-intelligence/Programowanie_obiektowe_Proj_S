using BudgetSystem.DTO.Notifications;
using BudgetSystem.Logic.Interfaces;
using BudgetSystem.Model;
using BudgetSystem.Utils;

namespace BudgetSystem.UI.ConsoleApp.Views;

public class MainConsoleView : MenuView {
    private readonly AccountsView _accountsView;
    private readonly TransactionsView _transactionsView;
    private readonly CategoriesView _categoriesView;
    private readonly BudgetView _budgetView;
    private readonly SavingsGoalsView _savingsGoalsView;
    private readonly ReportsView _reportsView;
    private readonly NotificationsView _notificationsView;
    private readonly CurrencyView _currencyView;
    private readonly IAccountService _accountService;
    private readonly IBudgetService _budgetService;
    private readonly INotificationService _notificationService;

    public MainConsoleView(AccountsView accountsView, TransactionsView transactionsView,
            CategoriesView categoriesView, BudgetView budgetView, SavingsGoalsView savingsGoalsView,
            ReportsView reportsView, NotificationsView notificationsView, CurrencyView currencyView,
            IAccountService accountService, IBudgetService budgetService, INotificationService notificationService) {
        _accountsView = accountsView;
        _transactionsView = transactionsView;
        _categoriesView = categoriesView;
        _budgetView = budgetView;
        _savingsGoalsView = savingsGoalsView;
        _reportsView = reportsView;
        _notificationsView = notificationsView;
        _currencyView = currencyView;
        _accountService = accountService;
        _budgetService = budgetService;
        _notificationService = notificationService;
    }

    protected override string Title => "BUDŻET DOMOWY";
    protected override string ExitLabel => "Wyjście";

    protected override List<(string Key, string Label, Action Action)> Options => [
        ("1", "Konta", _accountsView.Show),
        ("2", "Transakcje (wydatki i przychody)", _transactionsView.Show),
        ("3", "Kategorie", _categoriesView.Show),
        ("4", "Budżet miesięczny", _budgetView.Show),
        ("5", "Cele oszczędnościowe", _savingsGoalsView.Show),
        ("6", "Raporty", _reportsView.Show),
        ("7", "Powiadomienia", _notificationsView.Show),
        ("8", "Przelicznik walut", _currencyView.Show),
    ];

    public void Uruchom() {
        try {
            Show();
        }
        catch (EndOfStreamException) { }
        Console.WriteLine("Do zobaczenia!");
    }

    // krótkie podsumowanie nad menu głównym
    protected override void BeforeMenu() {
        Console.WriteLine($"Łączne saldo kont: {_accountService.GetTotalBalance(Currency.PLN).ToMoney()}");
        Console.WriteLine(_budgetService.GetStatus(DateTime.Today.Year, DateTime.Today.Month));

        var powiadomienia = _notificationService.GetNotifications(DateTime.Today);
        int wazne = powiadomienia.Count(n => n.Level != NotificationLevel.Info);
        if (powiadomienia.Count > 0)
            ConsoleInput.Warning($"Masz {powiadomienia.Count} powiadomień ({wazne} ważnych) - opcja 7.");
    }
}
