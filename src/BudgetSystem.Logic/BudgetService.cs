using Microsoft.EntityFrameworkCore;
using BudgetSystem.DAL;
using BudgetSystem.DTO.Budgets;
using BudgetSystem.Logic.Interfaces;
using BudgetSystem.Model;

namespace BudgetSystem.Logic;

public class BudgetService : IBudgetService {
    private readonly ApplicationDbContext _context;
    private readonly ICurrencyService _currencyService;

    public BudgetService(ApplicationDbContext context, ICurrencyService currencyService) {
        _context = context;
        _currencyService = currencyService;
    }

    public BudgetStatusResult SetMonthlyLimit(int year, int month, decimal limit) {
        var budzet = _context.Budgets.FirstOrDefault(b => b.Year == year && b.Month == month);
        if (budzet is null) {
            budzet = new Budget(year, month, limit);
            _context.Budgets.Add(budzet);
        }
        else {
            budzet.ChangeLimit(limit);
        }
        _context.SaveChanges();
        return GetStatus(year, month);
    }

    public BudgetStatusResult GetStatus(int year, int month) {
        var budzet = _context.Budgets.AsNoTracking().FirstOrDefault(b => b.Year == year && b.Month == month);
        return new BudgetStatusResult {
            Year = year,
            Month = month,
            Limit = budzet?.MonthlyLimit,
            Spent = ExpensesInMonth(year, month).Sum(ToPln)
        };
    }

    // grupowanie
    public List<CategoryLimitStatus> GetCategoryLimitStatuses(int year, int month) {
        var wydatki = ExpensesInMonth(year, month);
        var kategorie = _context.Categories.AsNoTracking().Where(c => c.Limit != null).ToList();

        var sumy = wydatki
            .GroupBy(e => e.CategoryId)
            .ToDictionary(g => g.Key, g => g.Sum(ToPln));

        return kategorie
            .Select(c => new CategoryLimitStatus {
                Category = c.Name,
                Limit = c.Limit!.Value,
                Spent = sumy.GetValueOrDefault(c.Id)
            })
            .OrderByDescending(s => s.PercentUsed)
            .ToList();
    }

    private List<Expense> ExpensesInMonth(int year, int month) =>
        _context.Expenses
            .AsNoTracking()
            .Include(e => e.Account)
            .Where(e => e.Date.Year == year && e.Date.Month == month)
            .ToList();

    private decimal ToPln(Expense e) => _currencyService.ConvertCurrency(e.Amount, e.Account.Currency, Currency.PLN);
}
