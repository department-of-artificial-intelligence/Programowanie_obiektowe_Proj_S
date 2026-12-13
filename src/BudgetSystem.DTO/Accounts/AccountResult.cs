using BudgetSystem.Utils.Abstractions;

namespace BudgetSystem.DTO.Accounts;

public class AccountResult : IPrintable {
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public string Currency { get; set; } = string.Empty;
    public int TransactionsCount { get; set; }

    public override string ToString() =>
        $"ID {Id}: {Name}, saldo {Balance:N2} {Currency} (transakcji: {TransactionsCount})";
}
