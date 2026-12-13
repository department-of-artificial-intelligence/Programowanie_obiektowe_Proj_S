using BudgetSystem.DTO.Accounts;
using BudgetSystem.DTO.Categories;
using BudgetSystem.DTO.SavingsGoals;
using BudgetSystem.DTO.Transactions;
using BudgetSystem.Model;

namespace BudgetSystem.Logic.Mapping;

public static class Mapping {
    public static AccountResult ToResult(this Account account) => new AccountResult {
        Id = account.Id,
        Name = account.Name,
        Balance = account.Balance,
        Currency = account.Currency.ToString(),
        TransactionsCount = account.Transactions.Count
    };

    public static CategoryResult ToResult(this Category category) => new CategoryResult {
        Id = category.Id,
        Name = category.Name,
        Limit = category.Limit
    };

    public static TransactionResult ToResult(this Transaction transaction) => new TransactionResult {
        Id = transaction.Id,
        Type = transaction.TypeName,
        Amount = transaction.Amount,
        BalanceEffect = transaction.BalanceEffect,
        Date = transaction.Date,
        Account = transaction.Account?.Name ?? string.Empty,
        Currency = transaction.Account?.Currency.ToString() ?? string.Empty,
        Description = transaction.Description,
        Category = (transaction as Expense)?.Category?.Name,
        Source = (transaction as Income)?.Source,
        IsRecurring = transaction is Expense { IsRecurring: true }
    };

    public static SavingsGoalResult ToResult(this SavingsGoal goal, DateTime today) => new SavingsGoalResult {
        Id = goal.Id,
        Name = goal.Name,
        TargetAmount = goal.TargetAmount,
        CollectedAmount = goal.CollectedAmount,
        ProgressPercent = goal.ProgressPercent,
        Deadline = goal.Deadline,
        MonthlyContributionNeeded = goal.MonthlyContributionNeeded(today),
        IsCompleted = goal.IsCompleted
    };
}
