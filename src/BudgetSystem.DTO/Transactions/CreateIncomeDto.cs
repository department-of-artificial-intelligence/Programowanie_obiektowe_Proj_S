namespace BudgetSystem.DTO.Transactions;

public class CreateIncomeDto {
    public int AccountId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public string Source { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
