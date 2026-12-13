using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using BudgetSystem.DAL;
using BudgetSystem.Logic;
using BudgetSystem.Logic.Interfaces;
using BudgetSystem.Model;
using BudgetSystem.UI.ConsoleApp.Views;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// ----- kontener DI ---------
var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) => {
        var connectionString = context.Configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

        services.AddTransient<ICurrencyService, CurrencyService>();
        services.AddTransient<IAccountService, AccountService>();
        services.AddTransient<ICategoryService, CategoryService>();
        services.AddTransient<ITransactionService, TransactionService>();
        services.AddTransient<IBudgetService, BudgetService>();
        services.AddTransient<ISavingsGoalService, SavingsGoalService>();
        services.AddTransient<IReportService, ReportService>();
        services.AddTransient<INotificationService, NotificationService>();

        services.AddTransient<AccountsView>();
        services.AddTransient<TransactionsView>();
        services.AddTransient<CategoriesView>();
        services.AddTransient<BudgetView>();
        services.AddTransient<SavingsGoalsView>();
        services.AddTransient<ReportsView>();
        services.AddTransient<NotificationsView>();
        services.AddTransient<CurrencyView>();
        services.AddTransient<MainConsoleView>();
    }).Build();


// --- migracja + dane startowe ----
using (var scope = host.Services.CreateScope()) {
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();

    if (!db.Accounts.Any()) {
        var dzis = DateTime.Today;
        var poczatekMiesiaca = new DateTime(dzis.Year, dzis.Month, 1);

        var jedzenie = new Category("Jedzenie", 1500m);
        var mieszkanie = new Category("Mieszkanie");
        var transport = new Category("Transport", 400m);
        var rozrywka = new Category("Rozrywka", 300m);
        var rachunki = new Category("Rachunki");
        var zdrowie = new Category("Zdrowie");
        db.Categories.AddRange(jedzenie, mieszkanie, transport, rozrywka, rachunki, zdrowie);

        var osobiste = new Account("Konto osobiste", 2500m);
        var oszczednosciowe = new Account("Konto oszczędnościowe", 8000m);
        var walutowe = new Account("Konto walutowe", 300m, Currency.EUR);
        db.Accounts.AddRange(osobiste, oszczednosciowe, walutowe);

        var transakcje = new List<Transaction>();
        // dwa poprzednie miesiące + bieżący
        for (int i = 2; i >= 0; i--) {
            var m = poczatekMiesiaca.AddMonths(-i);
            transakcje.Add(new Income(osobiste, 6200m, m.AddDays(9), "Wynagrodzenie", "Pensja"));
            transakcje.Add(new Expense(osobiste, mieszkanie, 1800m, m.AddDays(9), "Czynsz", isRecurring: i == 2));
            transakcje.Add(new Expense(osobiste, jedzenie, 420.35m + i * 37, m.AddDays(2), "Zakupy spożywcze"));
            transakcje.Add(new Expense(osobiste, jedzenie, 310.80m - i * 12, m.AddDays(16), "Zakupy spożywcze"));
            transakcje.Add(new Expense(osobiste, transport, 250m + i * 20, m.AddDays(5), "Paliwo"));
            transakcje.Add(new Expense(osobiste, rachunki, 189.99m, m.AddDays(14), "Prąd i internet", isRecurring: i == 2));
            transakcje.Add(new Expense(osobiste, rozrywka, 49.99m, m.AddDays(19), "Netflix", isRecurring: i == 2));
            transakcje.Add(new Expense(osobiste, rozrywka, 120m + i * 40, m.AddDays(21), "Kino i restauracja"));
        }
        transakcje.Add(new Expense(osobiste, zdrowie, 160m, poczatekMiesiaca.AddDays(3), "Wizyta u dentysty"));
        transakcje.Add(new Income(walutowe, 150m, poczatekMiesiaca.AddMonths(-1).AddDays(11), "Zlecenie", "Tłumaczenie"));
        transakcje.Add(new Expense(walutowe, rozrywka, 60m, poczatekMiesiaca.AddMonths(-1).AddDays(25), "Bilet na koncert"));

        // tylko transakcje do dzisiaj
        foreach (var t in transakcje.Where(t => t.Date <= dzis)) {
            t.Account.Apply(t);
            db.Transactions.Add(t);
        }

        db.Budgets.Add(new Budget(dzis.Year, dzis.Month, 4000m));

        var wakacje = new SavingsGoal("Wakacje", 6000m, poczatekMiesiaca.AddMonths(7));
        wakacje.AddFunds(1500m);
        var poduszka = new SavingsGoal("Poduszka finansowa", 20000m);
        poduszka.AddFunds(4200m);
        db.SavingsGoals.AddRange(wakacje, poduszka);

        db.SaveChanges();
    }

    Console.WriteLine($"W bazie jest {db.Accounts.Count()} kont, {db.Transactions.Count()} transakcji " +
                      $"i {db.Categories.Count()} kategorii");
}

// ---------------------URUCHOMIENIE APLIKACJI-------------------------------
using var appScope = host.Services.CreateScope();
var widok = appScope.ServiceProvider.GetRequiredService<MainConsoleView>();
widok.Uruchom();
