namespace BudgetSystem.Model;

using BudgetSystem.Utils.Abstractions;

public class Category : IPrintable {
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // miesięczny limit wydatków w kategorii (null = brak limitu)
    public decimal? Limit { get; set; }

    public List<Expense> Expenses { get; set; } = [];

    public Category() { }
    public Category(string name, decimal? limit = null) {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nazwa kategorii nie może być pusta.");
        Name = name.Trim();
        SetLimit(limit);
    }

    public void SetLimit(decimal? limit) {
        if (limit is <= 0)
            throw new ArgumentException("Limit musi być większy od 0.");
        Limit = limit;
    }

    public override string ToString() =>
        $"KATEGORIA {Id}: {Name}, limit: {(Limit.HasValue ? $"{Limit:N2} zł" : "brak")}";
}
