using Exchange.DTO.Results;
using Exchange.Model.DataModels;
using Exchange.Model.Enums;
using Exchange.Services.Interfaces;
using Exchange.Services.Mapping;

namespace Exchange.Services;

public class StatisticsService : IStatisticsService{
    private readonly ITransactionHistory _history;
    public StatisticsService(ITransactionHistory history) => _history = history;

    public int CountTransactions(int branchId, DateTime date) =>
        ForDay(branchId, date).Count;

    public decimal TotalValue(int branchId, DateTime date) =>
        ForDay(branchId, date).Sum(t => t.ValueInPln);

    public decimal AverageValue(int branchId, DateTime data) {
        var transactions = ForDay(branchId, data);
        return transactions.Count == 0 ? 0m : transactions.Average(t => t.ValueInPln);
    }
    public TransactionDto? LargestTransaction(int branchId, DateTime date) =>
        ForDay(branchId, date).MaxBy(t => t.ValueInPln)?.ToDto();

    public int CountOfType(int branchId, DateTime date, TransactionType type)  =>
        ForDay(branchId, date).Count(t => t.Type == type);

    public decimal TotalOfType(int branchId, DateTime date, TransactionType type) =>
        ForDay(branchId, date).Where(t => t.Type == type).Sum(t => t.ValueInPln);

    public List<TransactionDto> LatestTransactions(int branchId, int count) =>
        _history.Transactions
        .Where(t => t.Branch.Id == branchId)
        .OrderByDescending(t => t.Date)
        .ThenByDescending(t => t.Id)
        .Take(count)
        .Select(t => t.ToDto())
        .ToList();

    private List<Transaction> ForDay(int branchId, DateTime date) =>
        _history.Transactions.Where(t => t.Branch.Id == branchId && t.Date.Date == date.Date).ToList();
}
