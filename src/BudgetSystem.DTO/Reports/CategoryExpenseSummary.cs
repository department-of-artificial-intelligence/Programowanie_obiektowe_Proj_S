using BudgetSystem.Utils.Abstractions;

namespace BudgetSystem.DTO.Reports;

// klasa widokowa - suma wydatków w kategorii
public class CategoryExpenseSummary : IPrintable {
    public string Category { get; set; } = string.Empty;
    public int Count { get; set; }
    public decimal Total { get; set; }
    public decimal SharePercent { get; set; }

    public override string ToString() =>
        $"{Category}: {Total:N2} zł ({Count} wydatków, {SharePercent}%)";
}
