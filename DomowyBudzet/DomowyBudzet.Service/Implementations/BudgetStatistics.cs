using DomowyBudzet.DAL;
using DomowyBudzet.DTO.Results;
using DomowyBudzet.Model.DataModels;
using DomowyBudzet.Service.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace DomowyBudzet.Service.Implementations;

public class BudgetStatistics : BaseService, IBudgetStatistics {
    public BudgetStatistics(AppDbContext appDbContext): base(appDbContext) { }

    public IList<BudgetStatisticsTypeResult> GetStatisticsByType() {
        return _appDbContext.Transactions.AsNoTracking().GroupBy(x => x.Type).Select(x => new BudgetStatisticsTypeResult {
            Type = x.Key,
            TotalAmount = x.Sum(y => y.Amount),
            AverageAmount = x.Average(y => y.Amount),
            MaxAmount = x.Max(y => y.Amount),
            MinAmount = x.Min(y => y.Amount),
            TransactionsCount = x.Count()
        }).ToList();
    }

    public IList<BudgetStatisticsCategoryResult> GetStatisticsByCategory(TransactionType transactionType) {
        return _appDbContext.Transactions.AsNoTracking().Where(x => x.Type == transactionType).GroupBy(x => x.Category.Type).Select(x => new BudgetStatisticsCategoryResult {
            Category = x.Key,
            TotalAmount = x.Sum(y => y.Amount),
            AverageAmount = x.Average(y => y.Amount),
            MaxAmount = x.Max(y => y.Amount),
            MinAmount = x.Min(y => y.Amount),
            TransactionsCount = x.Count()
        }).ToList();
    }
}
