using Exchange.DTO.Results;
using Exchange.Model.DataModels;
using Exchange.Model.Enums;

namespace Exchange.Services.Interfaces;

public interface IStatisticsService {
    int CountTransactions(int branchId, DateTime date);
    decimal TotalValue(int branchId, DateTime date);
    decimal AverageValue(int branchId, DateTime date);
    TransactionDto? LargestTransaction(int branchId, DateTime date);
    int CountOfType(int branchId, DateTime date, TransactionType type);
    decimal TotalOfType(int branchId, DateTime date, TransactionType type);
    List<TransactionDto> LatestTransactions(int branchId, int count);

}
