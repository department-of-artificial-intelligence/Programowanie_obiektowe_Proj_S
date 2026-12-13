using BudgetSystem.DTO.Reports;
using BudgetSystem.Logic.Interfaces;
using BudgetSystem.Utils;

namespace BudgetSystem.UI.ConsoleApp.Views;

public class ReportsView : MenuView {
    private const int SzerokoscWykresu = 40;
    private readonly IReportService _reportService;

    public ReportsView(IReportService reportService) {
        _reportService = reportService;
    }

    protected override string Title => "RAPORTY";

    protected override List<(string Key, string Label, Action Action)> Options => [
        ("1", "Raport miesięczny", MonthlyReport),
        ("2", "Wykres wydatków wg kategorii", ExpenseChart),
        ("3", "Podsumowanie roczne", YearlySummary),
    ];

    private void MonthlyReport() {
        var (rok, miesiac) = ConsoleInput.ReadMonth();
        var raport = _reportService.GenerateMonthlyReport(rok, miesiac);

        ConsoleInput.Header($"RAPORT {raport.Month:00}.{raport.Year} (kwoty w PLN)");
        Console.WriteLine($"Przychody:   {raport.TotalIncome,12:N2}");
        Console.WriteLine($"Wydatki:     {raport.TotalExpenses,12:N2}");
        ConsoleInput.WriteColor($"Bilans:      {raport.Balance,12:N2}",
            raport.Balance >= 0 ? ConsoleColor.Green : ConsoleColor.Red);
        Console.WriteLine($"Oszczędności: {raport.SavingsRatePercent}% przychodów");
        if (raport.LargestExpense is not null)
            Console.WriteLine($"Największy wydatek: {raport.LargestExpense}");

        Console.WriteLine();
        if (raport.BudgetStatus.IsExceeded) ConsoleInput.Error(raport.BudgetStatus.ToString());
        else raport.BudgetStatus.Print();

        Console.WriteLine("\n--- Wydatki wg kategorii ---");
        raport.ExpensesByCategory.Print();
    }

    private void ExpenseChart() {
        var (rok, miesiac) = ConsoleInput.ReadMonth();
        var dane = _reportService.GenerateExpenseChart(rok, miesiac);
        ConsoleInput.Header($"WYDATKI {miesiac:00}.{rok}");
        DrawChart(dane);
    }

    private void YearlySummary() {
        int rok = ConsoleInput.ReadInt("Rok", DateTime.Today.Year);
        var miesiace = _reportService.GenerateYearlySummary(rok);
        ConsoleInput.Header($"PODSUMOWANIE {rok} (PLN)");
        foreach (var m in miesiace) {
            if (m.Balance < 0) ConsoleInput.Error(m.ToString());
            else m.Print();
        }
        decimal przychody = miesiace.Sum(m => m.Income);
        decimal wydatki = miesiace.Sum(m => m.Expenses);
        Console.WriteLine(new string('-', 70));
        Console.WriteLine($"RAZEM: przychody {przychody.ToMoney()}, wydatki {wydatki.ToMoney()}, bilans {(przychody - wydatki).ToMoney()}");
    }

    // prosty wykres słupkowy w konsoli
    private static void DrawChart(List<CategoryExpenseSummary> dane) {
        if (dane.Count == 0) {
            Console.WriteLine("(brak wydatków)");
            return;
        }
        int szerNazwy = dane.Max(d => d.Category.Length);
        decimal max = dane.Max(d => d.Total);
        ConsoleColor[] kolory = [ConsoleColor.Cyan, ConsoleColor.Magenta, ConsoleColor.Yellow,
            ConsoleColor.Green, ConsoleColor.Blue, ConsoleColor.Red];

        for (int i = 0; i < dane.Count; i++) {
            var d = dane[i];
            int dlugosc = max > 0 ? (int)Math.Round(d.Total / max * SzerokoscWykresu) : 0;
            Console.Write($"{d.Category.PadRight(szerNazwy)} | ");
            Console.ForegroundColor = kolory[i % kolory.Length];
            Console.Write(new string('█', Math.Max(dlugosc, 1)));
            Console.ResetColor();
            Console.WriteLine($" {d.Total:N2} zł ({d.SharePercent}%)");
        }
        Console.WriteLine($"{"SUMA".PadRight(szerNazwy)} | {dane.Sum(d => d.Total):N2} zł");
    }
}
