namespace BudgetSystem.Model;

using BudgetSystem.Utils.Abstractions;

public class SavingsGoal : IPrintable {
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal TargetAmount { get; set; }
    public decimal CollectedAmount { get; set; }
    public DateTime? Deadline { get; set; }

    public decimal Remaining => Math.Max(TargetAmount - CollectedAmount, 0m);
    public bool IsCompleted => CollectedAmount >= TargetAmount;
    public decimal ProgressPercent =>
        TargetAmount == 0 ? 0 : Math.Min(Math.Round(CollectedAmount / TargetAmount * 100, 1), 100m);

    public SavingsGoal() { }
    public SavingsGoal(string name, decimal targetAmount, DateTime? deadline = null) {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nazwa celu nie może być pusta.");
        if (targetAmount <= 0)
            throw new ArgumentException("Kwota docelowa musi być większa od 0.");
        Name = name.Trim();
        TargetAmount = targetAmount;
        Deadline = deadline;
    }

    public void AddFunds(decimal amount) {
        if (amount <= 0)
            throw new ArgumentException("Kwota musi być większa od 0.");
        if (IsCompleted)
            throw new InvalidOperationException($"Cel '{Name}' został już osiągnięty.");
        CollectedAmount += amount;
    }

    // ile trzeba odkładać miesięcznie, żeby zdążyć przed terminem
    public decimal? MonthlyContributionNeeded(DateTime today) {
        if (Deadline is null || IsCompleted)
            return null;
        int months = (Deadline.Value.Year - today.Year) * 12 + Deadline.Value.Month - today.Month;
        return Math.Round(Remaining / Math.Max(months, 1), 2);
    }

    public override string ToString() =>
        $"CEL {Id}: {Name}, {CollectedAmount:N2}/{TargetAmount:N2} zł ({ProgressPercent}%)";
}
