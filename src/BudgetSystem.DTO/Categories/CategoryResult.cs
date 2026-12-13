using BudgetSystem.Utils.Abstractions;

namespace BudgetSystem.DTO.Categories;

public class CategoryResult : IPrintable {
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal? Limit { get; set; }

    public override string ToString() =>
        $"ID {Id}: {Name}" + (Limit.HasValue ? $" (limit {Limit:N2} zł/mies.)" : "");
}
