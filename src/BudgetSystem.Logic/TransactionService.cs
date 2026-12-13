using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using BudgetSystem.DAL;
using BudgetSystem.DTO.Transactions;
using BudgetSystem.Logic.Interfaces;
using BudgetSystem.Logic.Mapping;
using BudgetSystem.Model;

namespace BudgetSystem.Logic;

public class TransactionService : ITransactionService {
    private readonly ApplicationDbContext _context;

    public TransactionService(ApplicationDbContext context) {
        _context = context;
    }

    public List<TransactionResult> GetAll() => GetWhere(t => true);

    public List<TransactionResult> GetWhere(Expression<Func<Transaction, bool>> filter) {
        var transakcje = _context.Transactions
            .AsNoTracking()
            .Include(t => t.Account)
            .Include(t => (t as Expense)!.Category)
            .Where(filter)
            .OrderBy(t => t.Date)
            .ThenBy(t => t.Id)
            .ToList();
        return transakcje.Select(t => t.ToResult()).ToList();
    }

    public List<TransactionResult> GetForMonth(int year, int month) =>
        GetWhere(t => t.Date.Year == year && t.Date.Month == month);

    public List<TransactionResult> GetRecurringExpenses() =>
        GetWhere(t => t is Expense && ((Expense)t).IsRecurring);

    public TransactionResult AddExpense(CreateExpenseDto dto) {
        var konto = _context.Accounts.Find(dto.AccountId)
            ?? throw new ArgumentException($"Nie ma konta o ID {dto.AccountId}.");
        var kategoria = _context.Categories.Find(dto.CategoryId)
            ?? throw new ArgumentException($"Nie ma kategorii o ID {dto.CategoryId}.");

        var wydatek = new Expense(konto, kategoria, dto.Amount, dto.Date, dto.Description, dto.IsRecurring);
        konto.Apply(wydatek);
        _context.Expenses.Add(wydatek);
        _context.SaveChanges();
        return wydatek.ToResult();
    }

    public TransactionResult AddIncome(CreateIncomeDto dto) {
        var konto = _context.Accounts.Find(dto.AccountId)
            ?? throw new ArgumentException($"Nie ma konta o ID {dto.AccountId}.");
        if (string.IsNullOrWhiteSpace(dto.Source))
            throw new ArgumentException("Źródło przychodu nie może być puste.");

        var przychod = new Income(konto, dto.Amount, dto.Date, dto.Source, dto.Description);
        konto.Apply(przychod);
        _context.Incomes.Add(przychod);
        _context.SaveChanges();
        return przychod.ToResult();
    }

    public void Delete(int transactionId) {
        var transakcja = _context.Transactions
            .Include(t => t.Account)
            .FirstOrDefault(t => t.Id == transactionId)
            ?? throw new ArgumentException($"Nie ma transakcji o ID {transactionId}.");

        transakcja.Account.Revert(transakcja);
        _context.Transactions.Remove(transakcja);
        _context.SaveChanges();
    }
}
