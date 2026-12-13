namespace BudgetSystem.Model;

public class Expense : Transaction {
    public bool IsRecurring { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public override decimal BalanceEffect => -Amount;
    public override string TypeName => "Wydatek";

    public Expense() { }
    public Expense(Account account, Category category, decimal amount, DateTime date,
        string description, bool isRecurring = false) : base(account, amount, date, description) {
        Category = category;
        IsRecurring = isRecurring;
    }

    // najbliższa data powtórzenia wydatku cyklicznego (co miesiąc, ten sam dzień)
    public DateTime? NextOccurrence(DateTime today) {
        if (!IsRecurring)
            return null;

        if (today.Date < Date.Date)
            return Date.Date;

        // dzień zapłaty liczy się jako już opłacony - szukamy od następnego dnia
        var start = today.Date == Date.Date ? today.Date.AddDays(1) : today.Date;
        var candidate = DateInMonth(start.Year, start.Month);
        if (candidate < start) {
            var next = start.AddMonths(1);
            candidate = DateInMonth(next.Year, next.Month);
        }
        return candidate;
    }

    private DateTime DateInMonth(int year, int month) =>
        new DateTime(year, month, Math.Min(Date.Day, DateTime.DaysInMonth(year, month)));
}
