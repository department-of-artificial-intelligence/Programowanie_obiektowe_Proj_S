namespace DomowyBudzet.Model.DataModels;

public class Transaction {
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; } = TransactionType.Expense;
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public override string ToString() {
        return $"ID: {Id}, Amount: {Amount}, Category: {Category}, Type: {Type}";
    }
}
