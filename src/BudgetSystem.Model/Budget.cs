namespace BudgetSystem.Model;

using BudgetSystem.Utils.Abstractions;

// miesięczny budżet (limit wszystkich wydatków w danym miesiącu)
public class Budget : IPrintable {
    public int Id { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal MonthlyLimit { get; set; }

    public Budget() { }
    public Budget(int year, int month, decimal monthlyLimit) {
        if (month is < 1 or > 12)
            throw new ArgumentException("Miesiąc musi być z zakresu 1-12.");
        if (year is < 2000 or > 2100)
            throw new ArgumentException("Niepoprawny rok.");
        Year = year;
        Month = month;
        ChangeLimit(monthlyLimit);
    }

    public void ChangeLimit(decimal monthlyLimit) {
        if (monthlyLimit <= 0)
            throw new ArgumentException("Limit budżetu musi być większy od 0.");
        MonthlyLimit = monthlyLimit;
    }

    public override string ToString() => $"BUDŻET {Month:00}.{Year}: limit {MonthlyLimit:N2} zł";
}
