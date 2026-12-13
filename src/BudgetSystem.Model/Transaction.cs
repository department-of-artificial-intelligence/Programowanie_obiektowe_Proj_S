namespace BudgetSystem.Model;

using BudgetSystem.Utils.Abstractions;

public abstract class Transaction : IPrintable {
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public string Description { get; set; } = string.Empty;

    public int AccountId { get; set; }
    public Account Account { get; set; } = null!;

    // o ile transakcja zmienia saldo konta (+ przychód, - wydatek)
    public abstract decimal BalanceEffect { get; }
    public abstract string TypeName { get; }

    protected Transaction() { }
    protected Transaction(Account account, decimal amount, DateTime date, string description) {
        if (amount <= 0)
            throw new ArgumentException("Kwota musi być większa od 0.");
        Account = account;
        Amount = amount;
        Date = date;
        Description = description?.Trim() ?? string.Empty;
    }

    public override string ToString() =>
        $"ID: {Id}\n{TypeName.ToUpper()}: {Amount:N2}\nDATA: {Date:d}\nOPIS: {Description}";
}
