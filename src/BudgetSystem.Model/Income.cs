namespace BudgetSystem.Model;

public class Income : Transaction {
    public string Source { get; set; } = string.Empty;

    public override decimal BalanceEffect => Amount;
    public override string TypeName => "Przychód";

    public Income() { }
    public Income(Account account, decimal amount, DateTime date, string source, string description = "")
        : base(account, amount, date, description) {
        Source = source?.Trim() ?? string.Empty;
    }
}
