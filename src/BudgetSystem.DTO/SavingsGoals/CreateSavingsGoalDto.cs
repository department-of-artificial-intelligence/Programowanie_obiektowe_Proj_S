namespace BudgetSystem.DTO.SavingsGoals;

public class CreateSavingsGoalDto {
    public string Name { get; set; } = string.Empty;
    public decimal TargetAmount { get; set; }
    public DateTime? Deadline { get; set; }
}
