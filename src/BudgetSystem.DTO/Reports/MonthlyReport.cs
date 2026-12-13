using BudgetSystem.DTO.Budgets;
using BudgetSystem.DTO.Transactions;

namespace BudgetSystem.DTO.Reports;

// klasa widokowa - raport miesięczny
public class MonthlyReport {
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal Balance => TotalIncome - TotalExpenses;
    public decimal SavingsRatePercent => TotalIncome > 0 ? Math.Round(Balance / TotalIncome * 100, 1) : 0;
    public TransactionResult? LargestExpense { get; set; }
    public List<CategoryExpenseSummary> ExpensesByCategory { get; set; } = [];
    public BudgetStatusResult BudgetStatus { get; set; } = new();
}
