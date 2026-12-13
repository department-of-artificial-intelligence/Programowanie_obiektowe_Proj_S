using BudgetSystem.DTO.Reports;

namespace BudgetSystem.Logic.Interfaces;

public interface IReportService {
    MonthlyReport GenerateMonthlyReport(int year, int month);
    List<CategoryExpenseSummary> GenerateExpenseChart(int year, int month);
    List<MonthSummary> GenerateYearlySummary(int year);
}
