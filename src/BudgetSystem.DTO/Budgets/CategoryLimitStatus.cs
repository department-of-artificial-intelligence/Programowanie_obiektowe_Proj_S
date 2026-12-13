using BudgetSystem.Utils.Abstractions;

namespace BudgetSystem.DTO.Budgets;

// klasa widokowa - wykorzystanie limitu kategorii w miesiącu
public class CategoryLimitStatus : IPrintable {
    public string Category { get; set; } = string.Empty;
    public decimal Limit { get; set; }
    public decimal Spent { get; set; }

    public decimal PercentUsed => Limit > 0 ? Math.Round(Spent / Limit * 100, 1) : 0;
    public bool IsExceeded => Spent > Limit;

    public override string ToString() =>
        $"{Category}: {Spent:N2} / {Limit:N2} zł ({PercentUsed}%)" + (IsExceeded ? " - PRZEKROCZONO!" : "");
}
