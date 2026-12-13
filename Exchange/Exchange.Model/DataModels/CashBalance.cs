namespace Exchange.Model.DataModels;

public class CashBalance
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public Currency Currency { get; set; } = null!;

}
