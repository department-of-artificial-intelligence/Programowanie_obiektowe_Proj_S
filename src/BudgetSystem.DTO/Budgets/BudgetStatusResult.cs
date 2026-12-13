using BudgetSystem.Utils.Abstractions;

namespace BudgetSystem.DTO.Budgets;

// klasa widokowa - wykorzystanie budżetu w miesiącu
public class BudgetStatusResult : IPrintable {
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal? Limit { get; set; }
    public decimal Spent { get; set; }

    public decimal? Remaining => Limit - Spent;
    public decimal? PercentUsed => Limit is > 0 ? Math.Round(Spent / Limit.Value * 100, 1) : null;
    public bool IsExceeded => Limit.HasValue && Spent > Limit.Value;

    public override string ToString() {
        if (!Limit.HasValue)
            return $"BUDŻET {Month:00}.{Year}: brak ustalonego limitu, wydano {Spent:N2} zł";
        return $"BUDŻET {Month:00}.{Year}: wydano {Spent:N2} z {Limit:N2} zł ({PercentUsed}%), " +
               (IsExceeded ? $"PRZEKROCZONO o {-Remaining:N2} zł" : $"zostało {Remaining:N2} zł");
    }
}
