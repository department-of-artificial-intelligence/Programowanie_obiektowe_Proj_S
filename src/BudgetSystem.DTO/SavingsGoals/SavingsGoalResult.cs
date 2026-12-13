using BudgetSystem.Utils.Abstractions;

namespace BudgetSystem.DTO.SavingsGoals;

public class SavingsGoalResult : IPrintable {
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal TargetAmount { get; set; }
    public decimal CollectedAmount { get; set; }
    public decimal ProgressPercent { get; set; }
    public DateTime? Deadline { get; set; }
    public decimal? MonthlyContributionNeeded { get; set; }
    public bool IsCompleted { get; set; }

    public override string ToString() {
        string pasek = new string('#', (int)(ProgressPercent / 5)).PadRight(20, '.');
        string termin = Deadline.HasValue ? $", termin {Deadline:dd.MM.yyyy}" : "";
        string miesiecznie = MonthlyContributionNeeded.HasValue
            ? $", odkładaj ~{MonthlyContributionNeeded:N2} zł/mies." : "";
        string status = IsCompleted ? " OSIĄGNIĘTY!" : "";
        return $"ID {Id}: {Name} [{pasek}] {CollectedAmount:N2}/{TargetAmount:N2} zł ({ProgressPercent}%)" +
               $"{termin}{miesiecznie}{status}";
    }
}
