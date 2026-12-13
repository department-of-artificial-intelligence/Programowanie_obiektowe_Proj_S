using BudgetSystem.Utils.Abstractions;

namespace BudgetSystem.DTO.Transactions;

public class TransactionResult : IPrintable {
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal BalanceEffect { get; set; }
    public DateTime Date { get; set; }
    public string Account { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? Source { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsRecurring { get; set; }

    public override string ToString() {
        string szczegol = Category ?? Source ?? "";
        string opis = string.IsNullOrWhiteSpace(Description) ? "" : $" - {Description}";
        string cykliczny = IsRecurring ? " [cykliczny]" : "";
        return $"ID {Id}: {Date:dd.MM.yyyy} {Type,-8} {BalanceEffect,12:+#,##0.00;-#,##0.00} {Currency} " +
               $"| {Account} | {szczegol}{opis}{cykliczny}";
    }
}
