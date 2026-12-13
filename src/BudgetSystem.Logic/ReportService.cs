using Microsoft.EntityFrameworkCore;
using BudgetSystem.DAL;
using BudgetSystem.DTO.Reports;
using BudgetSystem.Logic.Interfaces;
using BudgetSystem.Logic.Mapping;
using BudgetSystem.Model;

namespace BudgetSystem.Logic;

public class ReportService : IReportService {
    private readonly ApplicationDbContext _context;
    private readonly ICurrencyService _currencyService;
    private readonly IBudgetService _budgetService;

    public ReportService(ApplicationDbContext context, ICurrencyService currencyService, IBudgetService budgetService) {
        _context = context;
        _currencyService = currencyService;
        _budgetService = budgetService;
    }

    public MonthlyReport GenerateMonthlyReport(int year, int month) {
        var transakcje = TransactionsWhere(t => t.Date.Year == year && t.Date.Month == month);
        var wydatki = transakcje.OfType<Expense>().ToList();

        return new MonthlyReport {
            Year = year,
            Month = month,
            TotalIncome = transakcje.OfType<Income>().Sum(ToPln),
            TotalExpenses = wydatki.Sum(ToPln),
            LargestExpense = wydatki.OrderByDescending(ToPln).FirstOrDefault()?.ToResult(),
            ExpensesByCategory = GroupByCategory(wydatki),
            BudgetStatus = _budgetService.GetStatus(year, month)
        };
    }

    public List<CategoryExpenseSummary> GenerateExpenseChart(int year, int month) {
        var wydatki = TransactionsWhere(t => t.Date.Year == year && t.Date.Month == month)
            .OfType<Expense>()
            .ToList();
        return GroupByCategory(wydatki);
    }

    // grupowanie po miesiącach
    public List<MonthSummary> GenerateYearlySummary(int year) {
        var transakcje = TransactionsWhere(t => t.Date.Year == year);
        var wgMiesiecy = transakcje.GroupBy(t => t.Date.Month).ToDictionary(g => g.Key);

        return Enumerable.Range(1, 12)
            .Select(m => new MonthSummary {
                Month = m,
                Income = wgMiesiecy.TryGetValue(m, out var g1) ? g1.OfType<Income>().Sum(ToPln) : 0m,
                Expenses = wgMiesiecy.TryGetValue(m, out var g2) ? g2.OfType<Expense>().Sum(ToPln) : 0m
            })
            .ToList();
    }

    // grupowanie po kategoriach
    private List<CategoryExpenseSummary> GroupByCategory(List<Expense> wydatki) {
        decimal suma = wydatki.Sum(ToPln);
        return wydatki
            .GroupBy(e => e.Category.Name)
            .Select(g => new CategoryExpenseSummary {
                Category = g.Key,
                Count = g.Count(),
                Total = g.Sum(ToPln),
                SharePercent = suma > 0 ? Math.Round(g.Sum(ToPln) / suma * 100, 1) : 0
            })
            .OrderByDescending(s => s.Total)
            .ToList();
    }

    private List<Transaction> TransactionsWhere(System.Linq.Expressions.Expression<Func<Transaction, bool>> filtr) =>
        _context.Transactions
            .AsNoTracking()
            .Include(t => t.Account)
            .Include(t => (t as Expense)!.Category)
            .Where(filtr)
            .ToList();

    private decimal ToPln(Transaction t) => _currencyService.ConvertCurrency(t.Amount, t.Account.Currency, Currency.PLN);
}
