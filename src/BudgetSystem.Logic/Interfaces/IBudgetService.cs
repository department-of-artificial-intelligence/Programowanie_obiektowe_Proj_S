using BudgetSystem.DTO.Budgets;

namespace BudgetSystem.Logic.Interfaces;

public interface IBudgetService {
    BudgetStatusResult SetMonthlyLimit(int year, int month, decimal limit);
    BudgetStatusResult GetStatus(int year, int month);
    List<CategoryLimitStatus> GetCategoryLimitStatuses(int year, int month);
}
