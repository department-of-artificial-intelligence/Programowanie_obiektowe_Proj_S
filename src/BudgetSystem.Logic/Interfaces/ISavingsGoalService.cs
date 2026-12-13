using BudgetSystem.DTO.SavingsGoals;

namespace BudgetSystem.Logic.Interfaces;

public interface ISavingsGoalService {
    List<SavingsGoalResult> GetAll();
    SavingsGoalResult Create(CreateSavingsGoalDto dto);
    SavingsGoalResult AddFunds(int goalId, int accountId, decimal amount);
    void Delete(int goalId);
}
