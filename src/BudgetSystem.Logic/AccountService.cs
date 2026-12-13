using Microsoft.EntityFrameworkCore;
using BudgetSystem.DAL;
using BudgetSystem.DTO.Accounts;
using BudgetSystem.Logic.Interfaces;
using BudgetSystem.Logic.Mapping;
using BudgetSystem.Model;

namespace BudgetSystem.Logic;

public class AccountService : IAccountService {
    private readonly ApplicationDbContext _context;
    private readonly ICurrencyService _currencyService;

    public AccountService(ApplicationDbContext context, ICurrencyService currencyService) {
        _context = context;
        _currencyService = currencyService;
    }

    public List<AccountResult> GetAll() {
        var konta = _context.Accounts
            .AsNoTracking()
            .Include(a => a.Transactions)
            .OrderBy(a => a.Id)
            .ToList();
        return konta.Select(a => a.ToResult()).ToList();
    }

    public AccountResult Create(CreateAccountDto dto) {
        var waluta = _currencyService.ParseCurrency(dto.Currency);
        if (_context.Accounts.Any(a => a.Name == dto.Name.Trim()))
            throw new InvalidOperationException($"Konto o nazwie '{dto.Name.Trim()}' już istnieje.");

        var konto = new Account(dto.Name, dto.InitialBalance, waluta);
        _context.Accounts.Add(konto);
        _context.SaveChanges();
        return konto.ToResult();
    }

    public void Transfer(TransferDto dto) {
        if (dto.FromAccountId == dto.ToAccountId)
            throw new ArgumentException("Nie można przelać środków na to samo konto.");

        var z = _context.Accounts.Find(dto.FromAccountId)
            ?? throw new ArgumentException($"Nie ma konta o ID {dto.FromAccountId}.");
        var na = _context.Accounts.Find(dto.ToAccountId)
            ?? throw new ArgumentException($"Nie ma konta o ID {dto.ToAccountId}.");

        z.Withdraw(dto.Amount);
        na.Deposit(_currencyService.ConvertCurrency(dto.Amount, z.Currency, na.Currency));
        _context.SaveChanges();
    }

    public decimal GetTotalBalance(Currency targetCurrency) =>
        _context.Accounts
            .AsNoTracking()
            .ToList()
            .Sum(a => a.Balance >= 0
                ? _currencyService.ConvertCurrency(a.Balance, a.Currency, targetCurrency)
                : -_currencyService.ConvertCurrency(-a.Balance, a.Currency, targetCurrency));

    public void Delete(int accountId) {
        var konto = _context.Accounts.Find(accountId)
            ?? throw new ArgumentException($"Nie ma konta o ID {accountId}.");
        _context.Accounts.Remove(konto);
        _context.SaveChanges();
    }
}
