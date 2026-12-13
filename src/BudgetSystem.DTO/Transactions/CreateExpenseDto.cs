namespace BudgetSystem.DTO.Transactions;

public class CreateExpenseDto {
    public int AccountId { get; set; }
    public int CategoryId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public string Description { get; set; } = string.Empty;
    public bool IsRecurring { get; set; }
}
