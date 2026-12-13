using Microsoft.EntityFrameworkCore;
using BudgetSystem.DAL;
using BudgetSystem.DTO.SavingsGoals;
using BudgetSystem.Logic.Interfaces;
using BudgetSystem.Logic.Mapping;
using BudgetSystem.Model;

namespace BudgetSystem.Logic;

public class SavingsGoalService : ISavingsGoalService {
    private readonly ApplicationDbContext _context;
    private readonly ICurrencyService _currencyService;

    public SavingsGoalService(ApplicationDbContext context, ICurrencyService currencyService) {
        _context = context;
        _currencyService = currencyService;
    }

    public List<SavingsGoalResult> GetAll() {
        var cele = _context.SavingsGoals.AsNoTracking().OrderBy(s => s.Id).ToList();
        return cele.Select(s => s.ToResult(DateTime.Today)).ToList();
    }

    public SavingsGoalResult Create(CreateSavingsGoalDto dto) {
        if (dto.Deadline.HasValue && dto.Deadline.Value.Date <= DateTime.Today)
            throw new ArgumentException("Termin celu musi być w przyszłości.");

        var cel = new SavingsGoal(dto.Name, dto.TargetAmount, dto.Deadline);
        _context.SavingsGoals.Add(cel);
        _context.SaveChanges();
        return cel.ToResult(DateTime.Today);
    }

    // przelew z konta na cel (kwota w walucie konta, cel prowadzony w PLN)
    public SavingsGoalResult AddFunds(int goalId, int accountId, decimal amount) {
        var cel = _context.SavingsGoals.Find(goalId)
            ?? throw new ArgumentException($"Nie ma celu o ID {goalId}.");
        var konto = _context.Accounts.Find(accountId)
            ?? throw new ArgumentException($"Nie ma konta o ID {accountId}.");

        if (cel.IsCompleted)
            throw new InvalidOperationException($"Cel '{cel.Name}' został już osiągnięty.");

        konto.Withdraw(amount);
        cel.AddFunds(_currencyService.ConvertCurrency(amount, konto.Currency, Currency.PLN));
        _context.SaveChanges();
        return cel.ToResult(DateTime.Today);
    }

    public void Delete(int goalId) {
        var cel = _context.SavingsGoals.Find(goalId)
            ?? throw new ArgumentException($"Nie ma celu o ID {goalId}.");
        _context.SavingsGoals.Remove(cel);
        _context.SaveChanges();
    }
}
