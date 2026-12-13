using System.Linq.Expressions;
using BudgetSystem.DTO.Transactions;
using BudgetSystem.Model;

namespace BudgetSystem.Logic.Interfaces;

public interface ITransactionService {
    List<TransactionResult> GetAll();
    List<TransactionResult> GetWhere(Expression<Func<Transaction, bool>> filter);
    List<TransactionResult> GetForMonth(int year, int month);
    List<TransactionResult> GetRecurringExpenses();
    TransactionResult AddExpense(CreateExpenseDto dto);
    TransactionResult AddIncome(CreateIncomeDto dto);
    void Delete(int transactionId);
}
