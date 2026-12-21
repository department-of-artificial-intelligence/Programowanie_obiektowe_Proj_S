namespace Model;

public class Payment
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
}
