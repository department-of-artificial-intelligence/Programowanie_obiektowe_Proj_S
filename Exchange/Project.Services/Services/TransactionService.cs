using Exchange.DAL;
using Exchange.DTO.DTOs;
using Exchange.DTO.Results;
using Exchange.Model.DataModels;
using Exchange.Services.Interfaces;
using Exchange.Services.Mapping;
using Microsoft.EntityFrameworkCore;

namespace Exchange.Services;

public class TransactionService : ITransactionService, ITransactionHistory{
    private const string BaseCurrencyCode = "PLN";
    private readonly AppDbContext _context;
    private readonly IExchangeRateProvider _rateProvider;
    private readonly ICashRegisterService _cashRegisterService;

    //public TransactionService(List<Branch> branches,List<Customer> customers,
    //    IExchangeRateProvider rateProvider, ICashRegisterService cashRegisterService, Currency baseCurrency)
    //{
    //    _branches = branches;
    //    _customers = customers;
    //    _rateProvider = rateProvider;
    //    _cashRegisterService = cashRegisterService;
    //    _baseCurrency = baseCurrency;
    //}

    public TransactionService(AppDbContext context, IExchangeRateProvider rateProvider, ICashRegisterService cashRegisterService) {
        _context = context;
        _rateProvider = rateProvider;
        _cashRegisterService = cashRegisterService;
    }

    public IReadOnlyList<Transaction> Transactions =>
        _context.Transactions
        .Include(t => t.Branch)
        .Include(t => t.Employee)
        .Include(t => t.ForeignCurrency)
        .Include(t => t.Customer)
        .Include(t => ((CrossExchangeTransaction)t).CrossTargetCurrency)
        .OrderBy(t => t.Id)
        .ToList();

    public TransactionDto BuyCurrency(CreateBuyTransactionDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        ValidateAmount(dto.Amount);
        var branch = GetBranch(dto.BranchId);
        var employee = GetEmployee(branch, dto.EmployeeId);
        var rate = _rateProvider.GetActiveRate(dto.CurrencyCode);
        var baseCurrency = GetBaseCurrency();

        decimal totalPln = Round(dto.Amount * rate.BuyRate);
        ValidateLimit(employee, totalPln);

        _cashRegisterService.MoveCash(branch,
            currencyFromCustomer: rate.Currency, amountFromCustomer: dto.Amount,
            currencyToCustomer: baseCurrency, amountToCustomer: totalPln);

        return Save(new BuyTransaction {
            ForeignCurrency = rate.Currency,
            ForeignAmount = dto.Amount,
            AppliedRate = rate.BuyRate,
            ValueInPln = totalPln,
            Branch = branch,
            Employee = employee,
            Customer = FindCustomer(dto.CustomerId)
        });
    }

    public TransactionDto SellCurrency(CreateSellTransactionDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        ValidateAmount(dto.Amount);
        var branch = GetBranch(dto.BranchId);
        var employee = GetEmployee(branch, dto.EmployeeId);
        var rate = _rateProvider.GetActiveRate(dto.CurrencyCode);
        var baseCurrency = GetBaseCurrency();

        decimal totalPln = Round(dto.Amount * rate.SellRate);
        ValidateLimit(employee, totalPln);

        _cashRegisterService.MoveCash(branch,
            currencyFromCustomer: baseCurrency, amountFromCustomer: totalPln,
            currencyToCustomer: rate.Currency, amountToCustomer: dto.Amount);

        return Save(new SellTransaction {
            ForeignCurrency = rate.Currency,
            ForeignAmount = dto.Amount,
            AppliedRate = rate.SellRate,
            ValueInPln = totalPln,
            Branch = branch,
            Employee = employee,
            Customer = FindCustomer(dto.CustomerId)
        });
    }

    public TransactionDto ExchangeCrossCurrency(CreateCrossExchangeTransactionDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        ValidateAmount(dto.AmountFrom);
        if (dto.FromCurrencyCode == dto.ToCurrencyCode)
            throw new ArgumentException("Waluta źródłowa i docelowa muszą się różnić.");

        var branch = GetBranch(dto.BranchId);
        var employee = GetEmployee(branch, dto.EmployeeId);
        var fromRate = _rateProvider.GetActiveRate(dto.FromCurrencyCode);
        var toRate = _rateProvider.GetActiveRate(dto.ToCurrencyCode);

        decimal valuePln = dto.AmountFrom * fromRate.BuyRate;
        decimal amountTo = Round(valuePln / toRate.SellRate);
        ValidateLimit(employee, Round(valuePln));

        _cashRegisterService.MoveCash(branch,
            currencyFromCustomer: fromRate.Currency, amountFromCustomer: dto.AmountFrom,
            currencyToCustomer: toRate.Currency, amountToCustomer: amountTo);

        return Save(new CrossExchangeTransaction {
            ForeignCurrency = fromRate.Currency,
            ForeignAmount = dto.AmountFrom,
            CrossTargetCurrency = toRate.Currency,
            CrossTargetAmount = amountTo,
            AppliedRate = fromRate.BuyRate / toRate.SellRate,
            ValueInPln = Round(valuePln),
            Branch = branch,
            Employee = employee,
            Customer = FindCustomer(dto.CustomerId)
        });
    }

    // Metody pomocnicze - wyszukiwanie i zaokrąglanie
    private static void ValidateAmount(decimal amount) {
        if (amount <= 0)
            throw new ArgumentException("Kwota musi być większa od zera.");
    }

    private static void ValidateLimit(Employee employee, decimal valueInPln) {
        if (valueInPln > employee.TransactionLimitPln)
            throw new InvalidOperationException($"Przekroczono limit transakcji: wartość transakcji - {valueInPln} PLN, limit - {employee.TransactionLimitPln} PLN");
    }

    private static decimal Round(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private Branch GetBranch(int branchId) =>
        _context.Branches.Include(b => b.CashRegister).ThenInclude(c => c.Balances).ThenInclude(b => b.Currency)
        .SingleOrDefault(b => b.Id == branchId)
        ?? throw new InvalidOperationException($"Nie znaleziono oddziału o ID {branchId}.");

    private Employee GetEmployee(Branch branch, int employeeId) =>
        _context.Employees.SingleOrDefault(e => e.Id == employeeId && e.Branch!.Id == branch.Id)
        ?? throw new InvalidOperationException($"Pracownik {employeeId} nie pracuje w tym oddziale.");

    private Customer? FindCustomer(int? customerId) =>
        customerId is null ? null : _context.Customers.SingleOrDefault(c => c.Id == customerId);

    private Currency GetBaseCurrency() =>
        _context.Currencies.SingleOrDefault(c => c.Code == BaseCurrencyCode)
        ?? throw new InvalidOperationException($"Brak waluty bazowej {BaseCurrencyCode} w bazie danych.");

    // Zapis transakcji

    private TransactionDto Save(Transaction transaction) {
        try {
            using var dbTransaction = _context.Database.BeginTransaction();

            transaction.Date = DateTime.Now;
            _context.Transactions.Add(transaction);
            _context.SaveChanges();

            transaction.ReceiptNumber = $"R/{transaction.Date:yyyyMMdd}/{transaction.Id:D5}";
            _context.SaveChanges();

            dbTransaction.Commit();
            return transaction.ToDto();

        } catch {
            _context.ChangeTracker.Clear();
            throw;
        }
    }

}
