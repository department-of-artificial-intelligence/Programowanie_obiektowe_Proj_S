using DomowyBudzet.DTO.Results;
using DomowyBudzet.Model.DataModels;

namespace DomowyBudzet.Service.Abstractions;

public interface IBudgetStatistics {
    IList<BudgetStatisticsTypeResult> GetStatisticsByType();
    IList<BudgetStatisticsCategoryResult> GetStatisticsByCategory(TransactionType transactionType);
}